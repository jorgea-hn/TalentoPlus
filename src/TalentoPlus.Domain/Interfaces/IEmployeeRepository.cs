using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Domain.Interfaces;

public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(int id);
    Task<Employee?> GetByDocumentAsync(string document);
    Task<Employee?> GetByEmailAsync(string email);
    Task<IEnumerable<Employee>> GetAllAsync();
    Task<Employee> AddAsync(Employee employee);
    Task UpdateAsync(Employee employee);
    Task DeleteAsync(Employee employee);
    Task<bool> ExistsAsync(int id);
    Task<bool> DocumentNumberExistsAsync(string documentNumber);
    Task<int> GetTotalCountAsync();
    Task<int> GetCountByStatusAsync(int status);
    Task<int> GetCountByDepartmentAsync(int departmentId);
    Task<int> GetCountByPositionAsync(string position);
}