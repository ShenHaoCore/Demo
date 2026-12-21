# Demo.DistributedRateLimit.Api

对应笔记：稳定性 · 分布式令牌桶（实现篇）；机制概念见「令牌桶」专题。端口：5127（Development 下 API 文档：http://localhost:5127/scalar）

## 核心机制

- **集中式令牌桶**：所有实例共享同一套桶注册表（演示用进程内字典模拟 Redis 集中存储），按分区键独立计数——`userId` 优先，取不到再降到远端 IP。
- **一段原子逻辑**：`TokenBucketStore.TryAcquire` 复刻 Lua 脚本顺序：惰性补充 `min(b, tokens + r × 时间差)` → 封顶容量 → 判断扣减 → 回写；`lock` 模拟 Redis 单线程对 Lua 脚本的原子执行，避免读余额与扣减之间被并发穿插。
- **参数**：`Rate` = 每秒补 5 枚令牌（长期平均 QPS），`Capacity` = 桶容量 10（最大突发额度）；首次访问缺省满桶启动。
- **拒绝响应**：无令牌返回 429，带 `Retry-After` 与 `X-RateLimit-Remaining`（剩余令牌）；放行响应同样回传 `remaining`。

## 与生产 Redis + Lua 的对照

| 演示（本项目） | 生产落地 |
|---|---|
| 进程内 `Dictionary<string, Bucket>` | Redis Hash：`tokens` + `ts` 两个字段 |
| `lock` 保证整段原子 | Lua 脚本 `EVALSHA`，Redis 单线程原子执行 |
| 时间取 `DateTimeOffset.UtcNow` | 脚本内 `redis.call('TIME')` 取服务端时钟，避免节点漂移 |
| 重启桶清零、内存堆积 | `EXPIRE` 给空闲分区键兜底过期；Redis 持久化 |
| 单进程演示 | 多实例共享 Redis，总额度一致；热点键拆子键 |

> 本机未起 Redis，故演示用内存结构复刻同一套语义；接上 Redis 后把 `TokenBucketStore` 换成 StackExchange.Redis 调用同一段 Lua 即可，控制器与分区键逻辑不变。

## 关键文件

| 文件 | 说明 |
|---|---|
| [Services/TokenBucketStore.cs](Services/TokenBucketStore.cs) | 集中式桶注册表；`TryAcquire` 复刻 Lua 的补充 / 封顶 / 扣减 / 回写 |
| [Services/RateLimitOptions.cs](Services/RateLimitOptions.cs) | `Rate`（速率 r）/ `Capacity`（容量 b）配置绑定 |
| [Controllers/RateLimitController.cs](Controllers/RateLimitController.cs) | 分区键解析、取令牌、200 / 429 与响应头 |
| [Program.cs](Program.cs) | 选项绑定、Store 单例注册 |

## 运行

```bash
cd Demo.DistributedRateLimit.Api
dotnet run
```

```bash
# 同一用户连打 11 次：桶容量 10，前 10 次 200，第 11 次 429（带 Retry-After 与 remaining）
for i in $(seq 1 11); do curl -s -o /dev/null -w "%{http_code}\n" "http://localhost:5127/api/rate-limit/token?userId=alice"; done

# 换用户是独立配额，互不影响
curl "http://localhost:5127/api/rate-limit/token?userId=bob"

# 不带 userId 按远端 IP 分区；健康检查不受限
curl http://localhost:5127/health
```

## 笔记要点

- 速率 r 管长期平均 QPS，容量 b 管突发上限；桶里攒的令牌就是空闲期留下的"信用"。
- 分布式限流的关键是**集中存储 + 原子扣减**：多条命令分开发会被并发穿插导致超发，Lua（或分布式锁）把这几步压成一次原子操作。
- 分区键决定"限的是谁"：生产常见 userId、API Key、租户，组合成 `tenant:user:route`；IP 只作兜底。
- 拒绝必须返回 429 + `Retry-After`，不能用 503，避免客户端误判故障触发重试风暴。
