using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Application.Interfaces;

public interface IPdfGenerator
{
    Task<byte[]> GenerateEmployeePdfAsync(Employee employee);
}