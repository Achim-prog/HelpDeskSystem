using HelpDeskSystem.Application.Tickets;
using HelpDeskSystem.Domain.Entities;
using HelpDeskSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskSystem.Infrastructure.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly AppDbContext _db;

    public TicketRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<TicketEvent> AddAsync(TicketEvent entity, CancellationToken ct)
    {
        _db.TicketEvents.Add(entity);
        await _db.SaveChangesAsync(ct);
        await _db.Entry(entity).Reference(x => x.User).LoadAsync(ct);
        return entity;
    }

    public async Task<IReadOnlyList<TicketEvent>> GetAsync(TicketFilter filter, CancellationToken ct)
    {
        var query = _db.TicketEvents
            .AsNoTracking()
            .Include(x => x.User)
            .AsQueryable();

        if (filter.UserId.HasValue)
            query = query.Where(x => x.UserId == filter.UserId.Value);

        if (filter.TicketId.HasValue)
            query = query.Where(x => x.TicketId == filter.TicketId.Value);

        if (!string.IsNullOrWhiteSpace(filter.Type))
            query = query.Where(x => x.Type == filter.Type);

        if (!string.IsNullOrWhiteSpace(filter.Status))
            query = query.Where(x => x.Status == filter.Status);

        if (!string.IsNullOrWhiteSpace(filter.Priority))
            query = query.Where(x => x.Priority == filter.Priority);

        if (!string.IsNullOrWhiteSpace(filter.Severity))
            query = query.Where(x => x.Severity == filter.Severity);

        if (filter.From.HasValue)
            query = query.Where(x => x.CreatedAt >= filter.From.Value);

        if (filter.To.HasValue)
            query = query.Where(x => x.CreatedAt <= filter.To.Value);

        var page = Math.Max(filter.Page, 1);
        var pageSize = Math.Clamp(filter.PageSize, 1, 100);

        return await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public Task<TicketEvent?> GetByIdAsync(int id, CancellationToken ct)
    {
        return _db.TicketEvents
            .AsNoTracking()
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await _db.TicketEvents.FindAsync([id], ct);
        if (entity is null) return false;
        _db.TicketEvents.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}