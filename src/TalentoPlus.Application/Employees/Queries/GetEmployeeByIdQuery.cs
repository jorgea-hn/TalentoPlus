using MediatR;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Application.Employees.Queries;

public record GetEmployeeByIdQuery(int Id) : IRequest<EmployeeDto?>;

public class GetEmployeeByIdQueryHandler : IRequestHandler<GetEmployeeByIdQuery, EmployeeDto?>
{
    private readonly IEmployeeRepository _employeeRepository;

    public GetEmployeeByIdQueryHandler(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<EmployeeDto?> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.Id);
        if (employee == null)
            return null;

        return new EmployeeDto
        {
            Id = employee.Id,
            FullName = $"{employee.FirstName} {employee.LastName}",
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Document = employee.DocumentNumber.Value,
            Email = employee.Email.Value,
            Phone = employee.Phone.Value,
            Address = employee.Address,
            BirthDate = employee.BirthDate,
            HiringDate = employee.HiringDate,
            Position = employee.Position,
            Salary = employee.Salary.Amount,
            Status = employee.Status.ToString(),
            EducationLevel = employee.EducationLevel.ToString(),
            ProfessionalProfile = employee.ProfessionalProfile,
            DepartmentId = employee.DepartmentId,
            Department = employee.Department?.Name ?? ""
        };
    }
}
