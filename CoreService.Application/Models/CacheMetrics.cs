using System.Collections.Concurrent;

namespace CoreService.Application.Models;

public class CacheMetrics
{
    private long _totalHits = 0;
    private long _totalMisses = 0;
    private long _totalInvalidations = 0;
    private long _totalErrors = 0;
    private long _circuitBreakerTrips = 0;
    private readonly ConcurrentDictionary<string, long> _hitsByType = new();
    private readonly ConcurrentDictionary<string, long> _missesByType = new();
    private readonly ConcurrentDictionary<string, long> _invalidationsByType = new();
    private readonly ConcurrentDictionary<string, long> _errorsByType = new();
    private readonly ConcurrentDictionary<string, double> _averageResponseTimes = new();
    private readonly ConcurrentDictionary<string, long> _responseTimeCount = new();
    private DateTime _startTime = DateTime.UtcNow;

    public long TotalHits => _totalHits;
    public long TotalMisses => _totalMisses;
    public long TotalInvalidations => _totalInvalidations;
    public long TotalErrors => _totalErrors;
    public long CircuitBreakerTrips => _circuitBreakerTrips;
    public double HitRate => TotalHits + TotalMisses > 0 ? (double)TotalHits / (TotalHits + TotalMisses) : 0;
    public double ErrorRate => TotalHits + TotalMisses + TotalErrors > 0 ? (double)TotalErrors / (TotalHits + TotalMisses + TotalErrors) : 0;
    public Dictionary<string, long> HitsByType => new(_hitsByType);
    public Dictionary<string, long> MissesByType => new(_missesByType);
    public Dictionary<string, long> InvalidationsByType => new(_invalidationsByType);
    public Dictionary<string, long> ErrorsByType => new(_errorsByType);
    public Dictionary<string, double> AverageResponseTimes => new(_averageResponseTimes);
    public DateTime StartTime => _startTime;
    public TimeSpan Uptime => DateTime.UtcNow - _startTime;

    public void RecordHit(string type)
    {
        Interlocked.Increment(ref _totalHits);
        _hitsByType.AddOrUpdate(type, 1, (key, value) => value + 1);
    }

    public void RecordMiss(string type)
    {
        Interlocked.Increment(ref _totalMisses);
        _missesByType.AddOrUpdate(type, 1, (key, value) => value + 1);
    }

    public void RecordInvalidation(string type)
    {
        Interlocked.Increment(ref _totalInvalidations);
        _invalidationsByType.AddOrUpdate(type, 1, (key, value) => value + 1);
    }

    public void RecordError(string errorType)
    {
        Interlocked.Increment(ref _totalErrors);
        _errorsByType.AddOrUpdate(errorType, 1, (key, value) => value + 1);
    }

    public void RecordCircuitBreakerTrip()
    {
        Interlocked.Increment(ref _circuitBreakerTrips);
    }

    public void RecordResponseTime(string operation, double milliseconds)
    {
        _averageResponseTimes.AddOrUpdate(operation, milliseconds, (key, currentAvg) =>
        {
            var count = _responseTimeCount.AddOrUpdate(operation, 1, (k, v) => v + 1);
            return (currentAvg * (count - 1) + milliseconds) / count;
        });
    }

    public void Reset()
    {
        Interlocked.Exchange(ref _totalHits, 0);
        Interlocked.Exchange(ref _totalMisses, 0);
        Interlocked.Exchange(ref _totalInvalidations, 0);
        Interlocked.Exchange(ref _totalErrors, 0);
        Interlocked.Exchange(ref _circuitBreakerTrips, 0);
        _hitsByType.Clear();
        _missesByType.Clear();
        _invalidationsByType.Clear();
        _errorsByType.Clear();
        _averageResponseTimes.Clear();
        _responseTimeCount.Clear();
        _startTime = DateTime.UtcNow;
    }

    public Dictionary<string, object> GetSummary()
    {
        return new Dictionary<string, object>
        {
            ["TotalOperations"] = TotalHits + TotalMisses,
            ["HitRate"] = Math.Round(HitRate * 100, 2),
            ["ErrorRate"] = Math.Round(ErrorRate * 100, 2),
            ["TotalHits"] = TotalHits,
            ["TotalMisses"] = TotalMisses,
            ["TotalInvalidations"] = TotalInvalidations,
            ["TotalErrors"] = TotalErrors,
            ["CircuitBreakerTrips"] = CircuitBreakerTrips,
            ["Uptime"] = Uptime.ToString(@"dd\.hh\:mm\:ss"),
            ["StartTime"] = StartTime.ToString("yyyy-MM-dd HH:mm:ss UTC"),
            ["HitsByType"] = HitsByType,
            ["MissesByType"] = MissesByType,
            ["InvalidationsByType"] = InvalidationsByType,
            ["ErrorsByType"] = ErrorsByType,
            ["AverageResponseTimes"] = AverageResponseTimes.ToDictionary(kvp => kvp.Key, kvp => Math.Round(kvp.Value, 2))
        };
    }
}