using MediatR;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Application.Common.Models;

namespace TalentoPlus.Application.Employees.Queries.GetEmployees;

public record GetEmployeesQuery(string? SearchTerm = null, int PageNumber = 1, int PageSize = 10) : IRequest<PaginatedList<EmployeeDto>>;