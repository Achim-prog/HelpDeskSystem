using HelpDeskSystem.Domain.Entities;

namespace HelpDeskSystem.Application.Tickets;

public interface ITicketRepository
{
    Task<TicketEvent> AddAsync(TicketEvent entity, CancellationToken ct);
    Task<IReadOnlyList<TicketEvent>> GetAsync(TicketFilter filter, CancellationToken ct);
    Task<TicketEvent?> GetByIdAsync(int id, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}