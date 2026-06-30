namespace HelpDeskSystem.Application.Reports;

public record TicketReportRow(
    int Id,
    string UserName,
    int TicketId,
    string Type,
    string Status,
    string Priority,
    string Source,
    string Severity,
    DateTime CreatedAt,
    string Description
);