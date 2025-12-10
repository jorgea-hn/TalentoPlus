using MediatR;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Application.Files.Commands.ImportEmployeesFromExcel;

public class ImportEmployeesFromExcelHandler : IRequestHandler<ImportEmployeesFromExcelCommand, ImportResultDto>
{
    private readonly IExcelService _excelService;
    private readonly IEmployeeRepository _employeeRepository;

    public ImportEmployeesFromExcelHandler(IExcelService excelService, IEmployeeRepository employeeRepository)
    {
        _excelService = excelService;
        _employeeRepository = employeeRepository;
    }

    public async Task<ImportResultDto> Handle(ImportEmployeesFromExcelCommand request, CancellationToken cancellationToken)
    {
        var result = new ImportResultDto
        {
            Errors = new List<string>()
        };

        try
        {
            using var stream = request.File.OpenReadStream();
            var employees = await _excelService.ImportEmployeesFromExcelAsync(stream);
            
            foreach (var employee in employees)
            {
                try
                {
                    // Check if employee exists by document or email
                    var existing = await _employeeRepository.GetByDocumentAsync(employee.DocumentNumber.Value);
                    if (existing != null)
                    {
                        // Update existing
                        existing.Update(
                            employee.DocumentNumber,
                            employee.FirstName,
                            employee.LastName,
                            employee.Email,
                            employee.Phone,
                            employee.Address,
                            employee.BirthDate,
                            employee.HiringDate,
                            employee.Position,
                            employee.Salary,
                            employee.Status,
                            employee.EducationLevel,
                            employee.ProfessionalProfile,
                            employee.DepartmentId
                        );
                        await _employeeRepository.UpdateAsync(existing);
                        result.Updated++;
                    }
                    else
                    {
                        // Create new
                        await _employeeRepository.AddAsync(employee);
                        result.Created++;
                    }
                }
                catch (Exception ex)
                {
                    result.Failed++;
                    result.Errors.Add($"Error processing employee {employee.DocumentNumber.Value}: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            result.Errors.Add($"Fatal error importing file: {ex.Message}");
        }

        return result;
    }
}
