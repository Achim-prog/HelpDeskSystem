using HelpDeskSystem.Application.Analytics;
using HelpDeskSystem.Infrastructure.Analytics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskSystem.Api.Controllers;

[ApiController]
[Route("api/analytics")]
[Authorize(Roles = "Admin, Analyst")]
public class AnalyticsController : ControllerBase
{
    private readonly AnalyticsService _analyticsService;

    public AnalyticsController(AnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    [HttpGet("summary")]
    public async Task<ActionResult<AnalyticsSummaryDto>> Summary(DateTime? from, DateTime? to, CancellationToken ct)
    {
        return Ok(await _analyticsService.GetSummaryAsync(from, to, ct));
    }
}