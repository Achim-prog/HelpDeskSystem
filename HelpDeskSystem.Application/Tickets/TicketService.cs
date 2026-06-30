using HelpDeskSystem.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace HelpDeskSystem.Application.Tickets;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _repository;
    private readonly ILogger<TicketService> _logger;

    public TicketService(ITicketRepository repository, ILogger<TicketService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<TicketDto> CreateAsync(CreateTicketRequest request, int userId, CancellationToken ct)
    {
        // проверяем, что данные корректные
        if (string.IsNullOrWhiteSpace(request.Type))
            throw new ArgumentException("Тип события обязателен.");
        if (request.TicketId <= 0)
            throw new ArgumentException("Номер тикета должен быть больше 0.");

        // создаем сущность
        var entity = new TicketEvent
        {
            UserId = userId,
            TicketId = request.TicketId,
            Type = request.Type.Trim(),
            Status = string.IsNullOrWhiteSpace(request.Status) ? "New" : request.Status.Trim(),
            Priority = string.IsNullOrWhiteSpace(request.Priority) ? "Normal" : request.Priority.Trim(),
            Source = request.Source.Trim(),
            Description = request.Description.Trim(),
            Severity = string.IsNullOrWhiteSpace(request.Severity) ? "Info" : request.Severity.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _logger.LogInformation("Create ticket event {Type} for ticket {TicketId} by user {UserId}",
            entity.Type, entity.TicketId, userId);

        // СОХРАНЯЕМ
        var saved = await _repository.AddAsync(entity, ct);
        return ToDto(saved);
    }

    public async Task<IReadOnlyList<TicketDto>> GetAsync(TicketFilter filter, CancellationToken ct)
    {
        var events = await _repository.GetAsync(filter, ct);
        return events.Select(ToDto).ToList();
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        return _repository.DeleteAsync(id, ct);
    }

    // преобразуем скщность в DTO
    private static TicketDto ToDto(TicketEvent entity)
    {
        return new TicketDto(
            entity.Id,
            entity.UserId,
            entity.User.UserName,
            entity.TicketId,
            entity.Type,
            entity.Status,
            entity.Priority,
            entity.Source,
            entity.Description,
            entity.Severity,
            entity.CreatedAt
        );
    }
}