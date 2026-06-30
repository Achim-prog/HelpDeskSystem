namespace HelpDeskSystem.Application.Tickets;

// запрос на создание тикета от клиента
public record CreateTicketRequest(
    int TicketId,
    string Type,
    string Status,
    string Priority,
    string Source,
    string Description,
    string Severity = "Info"
);

// ответ с данными 
public record TicketDto(
    int Id,
    int UserId,
    string UserName,
    int TicketId,
    string Type,
    string Status,
    string Priority,
    string Source,
    string Description,
    string Severity,
    DateTime CreatedAt
);

// фильтр для списка
public class TicketFilter
{
    public int? UserId { get; set; }
    public int? TicketId { get; set; }
    public string? Type { get; set; }
    public string? Status { get; set; }
    public string? Priority { get; set; }
    public string? Severity { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}