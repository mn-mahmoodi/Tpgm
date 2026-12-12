using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Api.Controllers.Common;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    private readonly HealthCheckService _healthCheckService;
    private readonly ILogger<HealthController> _logger;

    public HealthController(
        HealthCheckService healthCheckService,
        ILogger<HealthController> logger)
    {
        _healthCheckService = healthCheckService;
        _logger = logger;
    }

    /// <summary>
    /// بررسی وضعیت سیستم
    /// </summary>
    [HttpGet("status")]
    public async Task<ActionResult<HealthCheckResponse>> GetStatus()
    {
        var result = await _healthCheckService.CheckHealthAsync();
        
        var statusCode = result.Status switch
        {
            HealthStatus.Healthy => StatusCodes.Status200OK,
            HealthStatus.Degraded => StatusCodes.Status200OK,
            HealthStatus.Unhealthy => StatusCodes.Status503ServiceUnavailable,
            _ => StatusCodes.Status500InternalServerError
        };

        return StatusCode(
            statusCode,
            new HealthCheckResponse
            {
                Status = result.Status.ToString(),
                TotalDuration = result.TotalDuration,
                Checks = result.Entries
                    .Select(e => new HealthCheckDetail
                    {
                        Name = e.Key,
                        Status = e.Value.Status.ToString(),
                        Duration = e.Value.Duration,
                        Description = e.Value.Description,
                        Exception = e.Value.Exception?.Message
                    })
                    .ToList()
            });
    }

    /// <summary>
    /// بررسی وضعیت پایگاه‌داده
    /// </summary>
    [HttpGet("database")]
    public async Task<ActionResult<HealthCheckResponse>> CheckDatabase()
    {
        var result = await _healthCheckService.CheckHealthAsync(new[] { "database" });
        
        return Ok(new HealthCheckResponse
        {
            Status = result.Status.ToString(),
            TotalDuration = result.TotalDuration,
            Checks = result.Entries
                .Select(e => new HealthCheckDetail
                {
                    Name = e.Key,
                    Status = e.Value.Status.ToString(),
                    Duration = e.Value.Duration,
                    Description = e.Value.Description
                })
                .ToList()
        });
    }

    /// <summary>
    /// بررسی وضعیت تمام سرویس‌ها
    /// </summary>
    [HttpGet("services")]
    public async Task<ActionResult<HealthCheckResponse>> CheckServices()
    {
        var result = await _healthCheckService.CheckHealthAsync();
        
        return Ok(new HealthCheckResponse
        {
            Status = result.Status.ToString(),
            TotalDuration = result.TotalDuration,
            Checks = result.Entries
                .Select(e => new HealthCheckDetail
                {
                    Name = e.Key,
                    Status = e.Value.Status.ToString(),
                    Duration = e.Value.Duration,
                    Description = e.Value.Description
                })
                .ToList()
        });
    }

    /// <summary>
    /// بررسی آماری سیستم
    /// </summary>
    [HttpGet("metrics")]
    public ActionResult<SystemMetrics> GetMetrics()
    {
        var process = System.Diagnostics.Process.GetCurrentProcess();
        
        return Ok(new SystemMetrics
        {
            Timestamp = DateTime.UtcNow,
            MemoryUsageMB = process.WorkingSet64 / (1024 * 1024),
            ProcessorUsagePercent = GetCpuUsage(),
            ThreadCount = process.Threads.Count,
            UptimeSeconds = (DateTime.UtcNow - process.StartTime.ToUniversalTime()).TotalSeconds
        });
    }

    /// <summary>
    /// بررسی پیوند شبکه
    /// </summary>
    [HttpGet("connectivity")]
    public async Task<ActionResult<ConnectivityCheckResult>> CheckConnectivity()
    {
        var checks = new List<ConnectivityDetail>();

        // بررسی اتصال اینترنت
        using (var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(5) })
        {
            try
            {
                await httpClient.GetAsync("https://www.google.com", HttpCompletionOption.ResponseHeadersRead);
                checks.Add(new ConnectivityDetail { Service = "Internet", Status = "Connected" });
            }
            catch
            {
                checks.Add(new ConnectivityDetail { Service = "Internet", Status = "Disconnected" });
            }
        }

        return Ok(new ConnectivityCheckResult
        {
            Timestamp = DateTime.UtcNow,
            Checks = checks
        });
    }

    /// <summary>
    /// پیام ساده بررسی
    /// </summary>
    [HttpGet("ping")]
    public ActionResult<PingResponse> Ping()
    {
        return Ok(new PingResponse
        {
            Message = "Pong",
            Timestamp = DateTime.UtcNow
        });
    }

    private static double GetCpuUsage()
    {
        var cpuCounter = new System.Diagnostics.PerformanceCounter(
            "Processor",
            "% Processor Time",
            "_Total",
            true);
        return cpuCounter.NextValue();
    }
}

// ===== Response DTOs =====

public class HealthCheckResponse
{
    public string? Status { get; set; }
    public TimeSpan TotalDuration { get; set; }
    public List<HealthCheckDetail> Checks { get; set; } = new();
}

public class HealthCheckDetail
{
    public string? Name { get; set; }
    public string? Status { get; set; }
    public TimeSpan Duration { get; set; }
    public string? Description { get; set; }
    public string? Exception { get; set; }
}

public class SystemMetrics
{
    public DateTime Timestamp { get; set; }
    public long MemoryUsageMB { get; set; }
    public double ProcessorUsagePercent { get; set; }
    public int ThreadCount { get; set; }
    public double UptimeSeconds { get; set; }
}

public class ConnectivityCheckResult
{
    public DateTime Timestamp { get; set; }
    public List<ConnectivityDetail> Checks { get; set; } = new();
}

public class ConnectivityDetail
{
    public string? Service { get; set; }
    public string? Status { get; set; }
}

public class PingResponse
{
    public string? Message { get; set; }
    public DateTime Timestamp { get; set; }
}
