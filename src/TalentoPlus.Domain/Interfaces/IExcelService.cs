using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Domain.Interfaces;

public interface IExcelService
{
    Task<IEnumerable<Employee>> ImportEmployeesFromExcelAsync(Stream fileStream);
}
