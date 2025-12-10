using MediatR;
using TalentoPlus.Application.DTOs;

namespace TalentoPlus.Application.Employees.Commands.CreateEmployee;

public record CreateEmployeeCommand(CreateEmployeeDto EmployeeDto) : IRequest<EmployeeDto>;