using HelpDeskSystem.Application.Analytics;
using HelpDeskSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace HelpDeskSystem.Infrastructure.Analytics;

public class AnalyticsService
{
    private readonly AppDbContext _db;
    private readonly IMemoryCache _cache;

    public AnalyticsService(AppDbContext db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task<AnalyticsSummaryDto> GetSummaryAsync(DateTime? from, DateTime? to, CancellationToken ct)
    {
        var start = from ?? DateTime.UtcNow.AddDays(-7);
        var end = to ?? DateTime.UtcNow;

        var cacheKey = $"summary:{start:yyyyMMddHH}:{end:yyyyMMddHH}";

        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2);

            var query = _db.TicketEvents.Where(x => x.CreatedAt >= start && x.CreatedAt <= end);

            var total = await query.CountAsync(ct);
            var uniqueUsers = await query.Select(x => x.UserId).Distinct().CountAsync(ct);
            var errors = await query.CountAsync(x => x.Severity == "Error", ct);

            
            // Сначала получаем данные из БД, потом группируем в памяти
            var statusGroups = await query
                .GroupBy(x => x.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToListAsync(ct);

            var topStatuses = statusGroups
                .Select(x => new StatusCountDto(x.Status, x.Count))
                .ToList();

            var priorityGroups = await query
                .GroupBy(x => x.Priority)
                .Select(g => new { Priority = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToListAsync(ct);

            var topPriorities = priorityGroups
                .Select(x => new PriorityCountDto(x.Priority, x.Count))
                .ToList();

            return new AnalyticsSummaryDto(total, uniqueUsers, errors, topStatuses, topPriorities);
        }) ?? new AnalyticsSummaryDto(0, 0, 0, new List<StatusCountDto>(), new List<PriorityCountDto>());
    }
}