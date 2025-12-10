using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using MediatR;
using TalentoPlus.Application.Employees.Queries;
using TalentoPlus.Application.Pdf.Commands.GenerateEmployeePdf;

namespace TalentoPlus.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class EmployeeApiController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmployeeApiController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMyInfo()
    {
        var employeeIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(employeeIdClaim) || !int.TryParse(employeeIdClaim, out int employeeId))
        {
            return Unauthorized();
        }

        var employee = await _mediator.Send(new GetEmployeeByIdQuery(employeeId));
        
        if (employee == null)
        {
            return NotFound("Empleado no encontrado");
        }

        return Ok(employee);
    }

    [HttpGet("resume")]
    public async Task<IActionResult> DownloadResume()
    {
        var employeeIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(employeeIdClaim) || !int.TryParse(employeeIdClaim, out int employeeId))
        {
            return Unauthorized();
        }

        var command = new GenerateEmployeePdfCommand(employeeId);
        var pdfBytes = await _mediator.Send(command);

        if (pdfBytes == null)
        {
            return NotFound("Empleado no encontrado");
        }

        return File(pdfBytes, "application/pdf", $"HojaDeVida_{employeeId}.pdf");
    }
}
