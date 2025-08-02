using System.ComponentModel.DataAnnotations;

namespace CoreService.Application.Common.Configuration;

public class RedisConfiguration
{
    public const string SectionName = "Redis";

    [Required]
    public string ConnectionString { get; set; } = string.Empty;

    [Range(0, 15)]
    public int Database { get; set; } = 0;

    public string KeyPrefix { get; set; } = "availability:";

    public TimeSpan DefaultTTL { get; set; } = TimeSpan.FromHours(1);

    [Range(1, 10)]
    public int MaxRetries { get; set; } = 3;

    public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(1);
}