# Demo

[![CI](https://github.com/ShenHaoCore/Demo/actions/workflows/ci.yml/badge.svg)](https://github.com/ShenHaoCore/Demo/actions/workflows/ci.yml)
[![Release](https://github.com/ShenHaoCore/Demo/actions/workflows/release.yml/badge.svg)](https://github.com/ShenHaoCore/Demo/releases)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

基于 [hao_notes](https://github.com/ShenHaoCore/hao_notes) 面试笔记的 **C# 独立 Demo 集合**（笔记只写对照要点，本仓才是可运行代码）。命名风格 `Demo.{主题}.Api`：

- **每个主题一个独立目录**，自带 `.sln`，互不引用、无 Shared 项目
- 端口从 **5101** 起，各项目固定互不冲突
- 笔记侧入口：[Demo短记](https://github.com/ShenHaoCore/hao_notes/blob/main/程序员/知识/99-示例/Demo/Demo短记.md)

## 环境

- .NET SDK 9.0+
- Linux（CI 已验证）；net9.0 标准 API，Windows / macOS 未在 CI 验证

## 项目一览

| 项目 | 端口 | 对应笔记 | 说明 |
|------|------|----------|------|
| [Demo.Rest.Api](Demo.Rest.Api/README.md) | 5101 | API/REST | HTTP 动词与资源设计 |
| [Demo.Versioning.Api](Demo.Versioning.Api/README.md) | 5102 | API/API版本化 | URL / Header 版本 |
| [Demo.ETag.Api](Demo.ETag.Api/README.md) | 5103 | API/ETag | If-Match 乐观并发 |
| [Demo.Idempotent.Api](Demo.Idempotent.Api/README.md) | 5104 | 分布式/幂等性 | Idempotency-Key |
| [Demo.Outbox.Api](Demo.Outbox.Api/README.md) | 5105 | 分布式/Outbox | Transactional Outbox |
| [Demo.Inbox.Api](Demo.Inbox.Api/README.md) | 5106 | 分布式/Inbox | Transactional Inbox |
| [Demo.MqConsumer.Api](Demo.MqConsumer.Api/README.md) | 5107 | 分布式/消息消费 | ACK / 重试 / DLQ |
| [Demo.Saga.Api](Demo.Saga.Api/README.md) | 5108 | 分布式/Saga | 编排式补偿 |
| [Demo.RateLimit.Api](Demo.RateLimit.Api/README.md) | 5109 | 弹性/限流 | 固定 / 滑动窗口 |
| [Demo.Retry.Api](Demo.Retry.Api/README.md) | 5110 | 弹性/重试 | 指数退避 |
| [Demo.CircuitBreaker.Api](Demo.CircuitBreaker.Api/README.md) | 5111 | 弹性/熔断 | 开/半开/关 |
| [Demo.ShortUrl.Api](Demo.ShortUrl.Api/README.md) | 5112 | 缓存/短网址 | 发号机+Base62 / Redis INCR 计次 |
| [Demo.Redis.Api](Demo.Redis.Api/README.md) | 5113 | 缓存/Redis缓存 | Cache-Aside（内存模拟） |
| [Demo.CacheProblems.Api](Demo.CacheProblems.Api/README.md) | 5114 | 缓存/缓存三大问题 | 穿透 / 击穿 / 雪崩 |
| [Demo.Seckill.Api](Demo.Seckill.Api/README.md) | 5115 | 缓存/秒杀 | 预扣 + 异步建单 |
| [Demo.PasswordAuth.Api](Demo.PasswordAuth.Api/README.md) | 5116 | 认证/密码认证 | PBKDF2 加盐哈希 |
| [Demo.JwtAuth.Api](Demo.JwtAuth.Api/README.md) | 5117 | 认证/JWT | Access + Refresh |
| [Demo.QrLogin.Api](Demo.QrLogin.Api/README.md) | 5118 | 认证/扫码登录 | Ticket 状态机 Mock |
| [Demo.Sso.Api](Demo.Sso.Api/README.md) | 5119 | 认证/单点登录 | 简化 CAS Ticket |
| [Demo.OptimisticLock.Api](Demo.OptimisticLock.Api/README.md) | 5120 | 存储/乐观锁 | 版本号 CAS |
| [Demo.DistributedLock.Api](Demo.DistributedLock.Api/README.md) | 5121 | 存储/分布式锁 | SET NX EX（内存） |
| [Demo.OrderTimeout.Api](Demo.OrderTimeout.Api/README.md) | 5122 | [超时关单](https://github.com/ShenHaoCore/hao_notes/blob/main/程序员/知识/02-后端/支付/01-超时关单与支付竞态.md) | TimingWheel / Redis ZSET / RabbitMQ DLX + CAS |
| [Demo.Payment.Api](Demo.Payment.Api/README.md) | 5123 | 支付相关 | HMAC 回调幂等入账 |
| [Demo.DiLifetime.Api](Demo.DiLifetime.Api/README.md) | 5124 | CSharp/DI生命周期 | 三种生命周期对比 |
| [Demo.I18n.Api](Demo.I18n.Api/README.md) | 5125 | CSharp/国际化 | 消息本地化 + 数据国际化 |
| [Demo.Configuration.Api](Demo.Configuration.Api/README.md) | 5126 | CSharp/配置 | 环境分层加载 / 覆盖优先级 / Options 校验 |
| [Demo.AsyncAwait.Console](Demo.AsyncAwait.Console/README.md) | — | CSharp/async与await | 并发与取消 |
| [Demo.Linq.Console](Demo.Linq.Console/README.md) | — | CSharp/LINQ | 常用算子演示 |
| [Demo.Delegates.Console](Demo.Delegates.Console/README.md) | — | CSharp/委托 | 委托 / 事件 / 多播 |
| [Demo.Algorithms.Tests](Demo.Algorithms.Tests/README.md) | — | 算法/* | `dotnet test`：双指针 / 链表 / 二叉树 |
| [Demo.TimingWheel.Console](Demo.TimingWheel.Console/README.md) | — | [分层时间轮](https://github.com/ShenHaoCore/hao_notes/blob/main/程序员/知识/04-基础/算法/07-分层时间轮.md) | 独立主题：`dotnet run` 演示 + `dotnet test` 单测 |

理论向笔记（CAP/BASE、选型对比、MySQL 索引原理等）不单独建可运行服务，相关点分散在上述 Demo 与注释中。

## 分支管理

采用 Git Flow（主干为 `master`），速查见 [docs/branch-management.md](docs/branch-management.md)。

## 运行单个项目

```bash
cd Demo.RateLimit.Api
dotnet run
```

Development 下访问 Scalar：`http://localhost:{端口}/scalar`  
健康检查：`GET /health`

## 约定

- 目标框架：`net9.0`；SDK 由 [global.json](global.json) 锁定，编译属性集中在 [Directory.Build.props](Directory.Build.props)，包版本集中在 [Directory.Packages.props](Directory.Packages.props)
- 代码风格：`.editorconfig` + CI `dotnet format` 门禁；依赖漏洞由 CI 拦截 High/Critical
- 应持久化的状态：各项目以进程内内存为主（教学简化）；需要持久化时可改为独立 SQLite，互不共享
- 日志与错误信息：简体中文
- Scalar API 文档：默认浅色模式（Scalar 默认行为，不再显式调用已废弃的 WithDarkMode）
- 项目之间零引用，便于单独拷贝学习
