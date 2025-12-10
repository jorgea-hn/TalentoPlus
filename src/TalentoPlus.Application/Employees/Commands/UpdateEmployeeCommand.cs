using MediatR;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Domain.Enums;
using TalentoPlus.Domain.Interfaces;
using TalentoPlus.Domain.ValueObjects;

namespace TalentoPlus.Application.Employees.Commands;

public record UpdateEmployeeCommand(int Id, UpdateEmployeeDto Dto) : IRequest<bool>;

public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, bool>
{
    private readonly IEmployeeRepository _employeeRepository;

    public UpdateEmployeeCommandHandler(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<bool> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.Id);
        if (employee == null)
            return false;

        var status = Enum.Parse<EmployeeStatus>(request.Dto.Status);
        var educationLevel = Enum.Parse<EducationLevel>(request.Dto.EducationLevel);

        employee.Update(
            new DocumentNumber(request.Dto.DocumentNumber),
            request.Dto.FirstName,
            request.Dto.LastName,
            new Email(request.Dto.Email),
            new PhoneNumber(request.Dto.Phone),
            request.Dto.Address,
            DateTime.SpecifyKind(request.Dto.BirthDate, DateTimeKind.Utc),
            DateTime.SpecifyKind(request.Dto.HiringDate, DateTimeKind.Utc),
            request.Dto.Position,
            new Salary(request.Dto.Salary),
            status,
            educationLevel,
            request.Dto.ProfessionalProfile,
            request.Dto.DepartmentId
        );

        await _employeeRepository.UpdateAsync(employee);
        return true;
    }
}
