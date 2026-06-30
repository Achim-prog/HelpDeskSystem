using HelpDeskSystem.Application.Reports;
using HelpDeskSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskSystem.Infrastructure.Reports;

public class ReportsService
{
    private readonly AppDbContext _db;
    private readonly CsvReportGenerator _csv;

    public ReportsService(AppDbContext db, CsvReportGenerator csv)
    {
        _db = db;
        _csv = csv;
    }

    public async Task<byte[]> BuildTicketsCsvAsync(DateTime? from, DateTime? to, CancellationToken ct)
    {
        var start = from ?? DateTime.UtcNow.AddDays(-7);
        var end = to ?? DateTime.UtcNow;

        var rows = await _db.TicketEvents
            .AsNoTracking()
            .Include(x => x.User)
            .Where(x => x.CreatedAt >= start && x.CreatedAt <= end)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new TicketReportRow(
                x.Id,
                x.User.UserName,
                x.TicketId,
                x.Type,
                x.Status,
                x.Priority,
                x.Source,
                x.Severity,
                x.CreatedAt,
                x.Description
            ))
            .ToListAsync(ct);

        return _csv.GenerateTicketsReport(rows);
    }
}