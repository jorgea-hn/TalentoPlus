using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Domain.Interfaces;

public interface IPdfService
{
    Task<byte[]> GenerateEmployeeResumeAsync(Employee employee);
}
