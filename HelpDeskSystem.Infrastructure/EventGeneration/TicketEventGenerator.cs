using HelpDeskSystem.Domain.Entities;
using HelpDeskSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskSystem.Infrastructure.EventGeneration;

public class TicketEventGenerator
{
    private readonly AppDbContext _db;
    private readonly Random _random = new();

    private static readonly string[] Types = { "TicketCreated", "TicketAssigned", "TicketUpdated", "TicketResolved", "TicketClosed" };
    private static readonly string[] Statuses = { "New", "InProgress", "Resolved", "Closed" };
    private static readonly string[] Priorities = { "Low", "Normal", "High", "Critical" };
    private static readonly string[] Sources = { "Web", "Email", "Phone", "Chat" };

    public TicketEventGenerator(AppDbContext db)
    {
        _db = db;
    }

    public async Task<int> GenerateAsync(int count, CancellationToken ct)
    {
        var userIds = await _db.Users.Select(x => x.Id).ToListAsync(ct);

        if (userIds.Count == 0)
            throw new Exception("Нет пользователей в базе! Сначала создайте пользователей.");

        var ticketCounter = 1000;

        for (var i = 0; i < count; i++)
        {
            var type = Types[_random.Next(Types.Length)];
            var status = Statuses[_random.Next(Statuses.Length)];
            var priority = Priorities[_random.Next(Priorities.Length)];

            _db.TicketEvents.Add(new TicketEvent
            {
                UserId = userIds[_random.Next(userIds.Count)],
                TicketId = ticketCounter + i,
                Type = type,
                Status = status,
                Priority = priority,
                Source = Sources[_random.Next(Sources.Length)],
                Description = $"Сгенерированное событие для тикета {ticketCounter + i}",
                Severity = type == "TicketCreated" ? "Info" : "Warning",
                CreatedAt = DateTime.UtcNow.AddMinutes(_random.Next(-10080, 0)) // последние 7 дней
            });
        }

        return await _db.SaveChangesAsync(ct);
    }
}