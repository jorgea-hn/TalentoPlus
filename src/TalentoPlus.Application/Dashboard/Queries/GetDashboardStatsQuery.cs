using MediatR;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Application.Dashboard.Queries;

public record GetDashboardStatsQuery : IRequest<DashboardStatsDto>;

public class GetDashboardStatsQueryHandler : IRequestHandler<GetDashboardStatsQuery, DashboardStatsDto>
{
    private readonly IEmployeeRepository _employeeRepository;

    public GetDashboardStatsQueryHandler(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<DashboardStatsDto> Handle(GetDashboardStatsQuery request, CancellationToken cancellationToken)
    {
        var totalEmployees = await _employeeRepository.GetTotalCountAsync();
        var activeEmployees = await _employeeRepository.GetCountByStatusAsync(1); // Active
        var inactiveEmployees = await _employeeRepository.GetCountByStatusAsync(2); // Inactive
        var vacationEmployees = await _employeeRepository.GetCountByStatusAsync(3); // Vacation

        return new DashboardStatsDto
        {
            TotalEmployees = totalEmployees,
            ActiveEmployees = activeEmployees,
            InactiveEmployees = inactiveEmployees,
            VacationEmployees = vacationEmployees
        };
    }
}
