using System.ComponentModel.DataAnnotations;

namespace CoreService.Application.Common.Configuration;

public class CacheConfiguration
{
    public const string SectionName = "Cache";

    public TimeSpan RulesTTL { get; set; } = TimeSpan.FromHours(2);

    public TimeSpan ServicesTTL { get; set; } = TimeSpan.FromHours(1);

    public TimeSpan BlockedDatesTTL { get; set; } = TimeSpan.FromMinutes(15);

    public bool EnableMetrics { get; set; } = true;

    public bool EnableHealthCheck { get; set; } = true;
}