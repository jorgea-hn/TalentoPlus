using MediatR;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Enums;
using TalentoPlus.Domain.Interfaces;
using TalentoPlus.Domain.ValueObjects;

namespace TalentoPlus.Application.Employees.Commands.CreateEmployee;

public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, EmployeeDto>
{
    private readonly IEmployeeRepository _employeeRepository;

    public CreateEmployeeCommandHandler(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<EmployeeDto> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var dto = request.EmployeeDto;

        var employee = new Employee(
            new DocumentNumber(dto.Document),
            dto.FirstName,
            dto.LastName,
            new Email(dto.Email),
            new PhoneNumber(dto.Phone ?? ""),
            dto.Address ?? "",
            DateTime.SpecifyKind(dto.BirthDate, DateTimeKind.Utc),
            DateTime.SpecifyKind(dto.HireDate, DateTimeKind.Utc),
            dto.Position,
            new Salary(dto.Salary),
            Enum.Parse<EmployeeStatus>(dto.Status, ignoreCase: true),
            Enum.Parse<EducationLevel>(dto.EducationLevel, ignoreCase: true),
            dto.ProfessionalProfile ?? "",
            dto.DepartmentId
        );

        await _employeeRepository.AddAsync(employee);

        // Mapear a DTO
        return new EmployeeDto
        {
            Id = employee.Id,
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
        };
    }
}