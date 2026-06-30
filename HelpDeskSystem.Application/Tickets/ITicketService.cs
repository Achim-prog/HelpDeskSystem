namespace HelpDeskSystem.Application.Tickets;

public interface ITicketService
{
    Task<TicketDto> CreateAsync(CreateTicketRequest request, int userId, CancellationToken ct);
    Task<IReadOnlyList<TicketDto>> GetAsync(TicketFilter filter, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}