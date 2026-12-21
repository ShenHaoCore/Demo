using Demo.DistributedRateLimit.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Demo.DistributedRateLimit.Api.Controllers;

[ApiController]
[Route("api/rate-limit")]
public sealed class RateLimitController : ControllerBase
{
    private readonly TokenBucketStore _store;
    private readonly RateLimitOptions _options;

    public RateLimitController(TokenBucketStore store, IOptions<RateLimitOptions> options)
    {
        _store = store;
        _options = options.Value;
    }

    /// <summary>按分区键取一枚令牌：拿到放行，拿不到返回 429。</summary>
    [HttpGet("token")]
    public IActionResult Take([FromQuery] string? userId)
    {
        var partition = userId
            ?? Request.HttpContext.Connection.RemoteIpAddress?.ToString()
            ?? "anonymous";
        var key = $"bucket:{partition}";
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        var (allowed, remaining) = _store.TryAcquire(key, _options.Rate, _options.Capacity, 1, now);

        Response.Headers["X-RateLimit-Remaining"] = remaining.ToString("0.##");

        if (!allowed)
        {
            Response.Headers["Retry-After"] = "1";
            return StatusCode(StatusCodes.Status429TooManyRequests, new
            {
                message = "请求过于频繁，请稍后重试",
                remaining
            });
        }

        return Ok(new { message = "放行", remaining, key });
    }
}
