using MediatR;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Application.Common.Models;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Application.Employees.Queries.GetEmployees;

public class GetEmployeesQueryHandler : IRequestHandler<GetEmployeesQuery, PaginatedList<EmployeeDto>>
{
    private readonly IEmployeeRepository _employeeRepository;

    public GetEmployeesQueryHandler(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<PaginatedList<EmployeeDto>> Handle(GetEmployeesQuery request, CancellationToken cancellationToken)
    {
        var employees = await _employeeRepository.GetAllAsync();

        // Filter
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.ToLower();
            employees = employees.Where(e => 
                e.FirstName.ToLower().Contains(term) || 
                e.LastName.ToLower().Contains(term) ||
                e.DocumentNumber.Value.Contains(term) ||
                e.Email.Value.ToLower().Contains(term) ||
                e.Position.ToLower().Contains(term) ||
                (e.Department != null && e.Department.Name.ToLower().Contains(term))
            );
        }

        // Map to DTO
        var dtos = employees.Select(employee => new EmployeeDto
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            FullName = $"{employee.FirstName} {employee.LastName}",
            Document = employee.DocumentNumber.Value,
            Email = employee.Email.Value,
            Phone = employee.Phone.Value,
            Address = employee.Address,
            BirthDate = employee.BirthDate,
            HireDate = employee.HiringDate,
            Position = employee.Position,
            Salary = employee.Salary.Amount,
            Status = employee.Status.ToString(),
            EducationLevel = employee.EducationLevel.ToString(),
            ProfessionalProfile = employee.ProfessionalProfile,
            DepartmentId = employee.DepartmentId,
            Department = employee.Department?.Name ?? ""
        });

        // Paginate
        return PaginatedList<EmployeeDto>.Create(dtos, request.PageNumber, request.PageSize);
    }
}