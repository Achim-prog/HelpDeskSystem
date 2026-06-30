using HelpDeskSystem.Infrastructure.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskSystem.Api.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = "Admin, Analyst")]
public class ReportsController : ControllerBase
{
    private readonly ReportsService _reportsService;

    public ReportsController(ReportsService reportsService)
    {
        _reportsService = reportsService;
    }

    [HttpGet("tickets.csv")]
    public async Task<IActionResult> TicketsCsv(DateTime? from, DateTime? to, CancellationToken ct)
    {
        var bytes = await _reportsService.BuildTicketsCsvAsync(from, to, ct);
        return File(bytes, "text/csv; charset=utf-8", "tickets-report.csv");
    }
}