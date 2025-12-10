using MediatR;
using Microsoft.AspNetCore.Mvc;
using TalentoPlus.Application.Dashboard.Queries;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Web.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ApiController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public ApiController(IMediator mediator, IDepartmentRepository departmentRepository, IEmployeeRepository employeeRepository)
    {
        _mediator = mediator;
        _departmentRepository = departmentRepository;
        _employeeRepository = employeeRepository;
    }

    [HttpGet("stats")]
    public async Task<ActionResult<DashboardStatsDto>> GetStats()
    {
        var stats = await _mediator.Send(new GetDashboardStatsQuery());
        return Ok(stats);
    }

    [HttpGet("departments")]
    public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetDepartments()
    {
        var departments = await _departmentRepository.GetAllAsync();
        return Ok(departments.Select(d => new DepartmentDto { Id = d.Id, Name = d.Name }));
    }

    [HttpGet("employees/recent")]
    public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetRecentEmployees()
    {
        var employees = await _employeeRepository.GetAllAsync();
        var recent = employees.OrderByDescending(e => e.HiringDate).Take(5)
            .Select(e => new EmployeeDto
            {
                Id = e.Id,
                FullName = $"{e.FirstName} {e.LastName}",
                Position = e.Position,
                Department = e.Department?.Name ?? "",
                Status = e.Status.ToString()
            });
        return Ok(recent);
    }
}
