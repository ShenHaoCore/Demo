namespace Demo.DistributedRateLimit.Api.Services;

/// <summary>限流参数绑定（对应令牌桶的速率 r 与桶容量 b）。</summary>
public sealed class RateLimitOptions
{
    /// <summary>每秒补充的令牌数（长期平均 QPS 上限）。</summary>
    public double Rate { get; set; } = 5;

    /// <summary>桶容量（最大突发额度）。</summary>
    public double Capacity { get; set; } = 10;
}
