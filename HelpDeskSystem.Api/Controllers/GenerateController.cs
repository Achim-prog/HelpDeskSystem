using HelpDeskSystem.Infrastructure.EventGeneration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskSystem.Api.Controllers;

[ApiController]
[Route("api/generate")]
[Authorize(Roles = "Admin")]
public class GenerateController : ControllerBase
{
    private readonly TicketEventGenerator _generator;

    public GenerateController(TicketEventGenerator generator)
    {
        _generator = generator;
    }

    [HttpPost("tickets")]
    public async Task<ActionResult<object>> Generate(int count = 100, CancellationToken ct = default)
    {
        var safeCount = Math.Clamp(count, 1, 10000);
        var created = await _generator.GenerateAsync(safeCount, ct);
        return Ok(new { created, message = $"Создано {created} тикетов" });
    }
}