namespace HelpDeskSystem.Application.Analytics;

public record AnalyticsSummaryDto(
    int TotalEvents,
    int UniqueUsers,
    int Errors,
    IReadOnlyList<StatusCountDto> TopStatuses,
    IReadOnlyList<PriorityCountDto> TopPriorities
);

public record StatusCountDto(string Status, int Count);
public record PriorityCountDto(string Priority, int Count);