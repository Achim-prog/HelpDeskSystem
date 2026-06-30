using HelpDeskSystem.Application.Tickets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace HelpDeskSystem.Api.Controllers;

[ApiController]
[Route("api/tickets")]
[Authorize]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _service;

    public TicketsController(ITicketService service)
    {
        _service = service;
    }

    // получить список тикетов
    [HttpGet]
    [Authorize(Roles = "Admin, Analyst, Operator")]
    public async Task<ActionResult<IReadOnlyList<TicketDto>>> Get(
        [FromQuery] TicketFilter filter,
        CancellationToken ct)
    {
        var result = await _service.GetAsync(filter, ct);
        return Ok(result);
    }

    // создать новый тикет
    [HttpPost]
    [Authorize(Roles = "Admin, Operator")]
    public async Task<ActionResult<TicketDto>> Create(
        CreateTicketRequest request,
        CancellationToken ct)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        if (userId == 0)
            return Unauthorized();

        var result = await _service.CreateAsync(request, userId, ct);
        return Created($"/api/tickets/{result.Id}", result);
    }

    // удалить тикет
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _service.DeleteAsync(id, ct);
        return deleted ? NoContent() : NotFound();
    }
}