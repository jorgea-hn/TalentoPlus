using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using TalentoPlus.Application.AI.Commands;
using TalentoPlus.Application.Dashboard.Queries;
using TalentoPlus.Application.DTOs;

namespace TalentoPlus.Web.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly IMediator _mediator;

    public DashboardController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index()
    {
        var stats = await _mediator.Send(new GetDashboardStatsQuery());
        return View(stats);
    }

    [HttpPost]
    public async Task<IActionResult> AskAi([FromBody] AiQueryDto query)
    {
        var result = await _mediator.Send(new ProcessAiQueryCommand(query.Query));
        return Json(result);
    }
}
