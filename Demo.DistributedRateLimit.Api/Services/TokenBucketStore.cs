namespace Demo.DistributedRateLimit.Api.Services;

/// <summary>
/// 集中式令牌桶注册表。
/// 演示用进程内字典模拟 Redis 集中存储，lock 模拟 Redis 单线程对 Lua 脚本的原子执行；
/// 生产替换为 Redis Hash + Lua 脚本（EVALSHA），方法语义保持一致：惰性补充 → 封顶 → 判断扣减 → 回写。
/// </summary>
public sealed class TokenBucketStore
{
    private sealed class Bucket
    {
        public double Tokens;
        public long LastRefillSeconds;
    }

    private readonly Dictionary<string, Bucket> _buckets = new();
    private readonly object _gate = new();

    /// <summary>
    /// 复刻分布式 Lua 脚本的一段逻辑，整段在锁内原子完成，避免读余额与扣减之间被并发穿插。
    /// </summary>
    /// <param name="key">分区键（userId / IP / 租户组合）</param>
    /// <param name="rate">每秒补充令牌数 r</param>
    /// <param name="capacity">桶容量 b</param>
    /// <param name="permits">本次扣减令牌数 n</param>
    /// <param name="nowSeconds">当前 Unix 秒（生产由 Redis TIME 提供）</param>
    public (bool Allowed, double Remaining) TryAcquire(
        string key, double rate, double capacity, int permits, long nowSeconds)
    {
        lock (_gate)
        {
            if (!_buckets.TryGetValue(key, out var bucket))
            {
                // 缺省满桶启动；冷启动语义（空桶 / 满桶）按业务定
                bucket = new Bucket { Tokens = capacity, LastRefillSeconds = nowSeconds };
                _buckets[key] = bucket;
            }

            // 惰性补充：tokens = min(b, tokens + r × 时间差)
            var elapsed = Math.Max(0, nowSeconds - bucket.LastRefillSeconds);
            bucket.Tokens = Math.Min(capacity, bucket.Tokens + rate * elapsed);
            bucket.LastRefillSeconds = nowSeconds;

            if (bucket.Tokens < permits)
            {
                return (false, Math.Round(bucket.Tokens, 2));
            }

            bucket.Tokens -= permits;
            return (true, Math.Round(bucket.Tokens, 2));
        }
    }
}
