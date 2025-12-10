using OfficeOpenXml;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Enums;
using TalentoPlus.Domain.Interfaces;
using TalentoPlus.Domain.ValueObjects;

namespace TalentoPlus.Infrastructure.Services;

public class ExcelService : IExcelService
{
    public async Task<IEnumerable<Employee>> ImportEmployeesFromExcelAsync(Stream fileStream)
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        
        var employees = new List<Employee>();

        using var package = new ExcelPackage(fileStream);
        var worksheet = package.Workbook.Worksheets[0];
        
        // Assuming headers are in row 1, data starts from row 2
        int rowCount = worksheet.Dimension.Rows;

        for (int row = 2; row <= rowCount; row++)
        {
            try
            {
                // Read from Excel columns (adjust indices based on your Excel structure)
                var documentNumber = worksheet.Cells[row, 1].Text.Trim();
                var firstName = worksheet.Cells[row, 2].Text.Trim();
                var lastName = worksheet.Cells[row, 3].Text.Trim();
                var birthDate = ParseDate(worksheet.Cells[row, 4].Text);
                var address = worksheet.Cells[row, 5].Text.Trim();
                var phone = worksheet.Cells[row, 6].Text.Trim();
                var email = worksheet.Cells[row, 7].Text.Trim();
                var position = worksheet.Cells[row, 8].Text.Trim();
                var salary = ParseDecimal(worksheet.Cells[row, 9].Text);
                var hiringDate = ParseDate(worksheet.Cells[row, 10].Text);
                var status = ParseEmployeeStatus(worksheet.Cells[row, 11].Text);
                var educationLevel = ParseEducationLevel(worksheet.Cells[row, 12].Text);
                var professionalProfile = worksheet.Cells[row, 13].Text.Trim();
                var departmentName = worksheet.Cells[row, 14].Text.Trim();

                // Map department name to ID (hardcoded based on seeded data)
                int departmentId = MapDepartmentNameToId(departmentName);

                var employee = new Employee(
                    new DocumentNumber(documentNumber),
                    firstName,
                    lastName,
                    new Email(email),
                    new PhoneNumber(phone),
                    address,
                    birthDate,
                    hiringDate,
                    position,
                    new Salary(salary),
                    status,
                    educationLevel,
                    professionalProfile,
                    departmentId
                );

                employees.Add(employee);
            }
            catch (Exception ex)
            {
                // Log or handle individual row errors
                Console.WriteLine($"Error importing row {row}: {ex.Message}");
            }
        }

        return await Task.FromResult(employees);
    }

    private DateTime ParseDate(string dateText)
    {
        if (DateTime.TryParse(dateText, out var date))
            return DateTime.SpecifyKind(date, DateTimeKind.Utc);
        return DateTime.UtcNow;
    }

    private decimal ParseDecimal(string text)
    {
        text = text.Replace("$", "").Replace(",", "").Trim();
        if (decimal.TryParse(text, out var value))
            return value;
        return 0;
    }

    private EmployeeStatus ParseEmployeeStatus(string status)
    {
        return status.ToLower() switch
        {
            "activo" => EmployeeStatus.Active,
            "inactivo" => EmployeeStatus.Inactive,
            "vacaciones" or "vacaciones profesional" or "vacaciones maestria" => EmployeeStatus.Vacation,
            _ => EmployeeStatus.Active
        };
    }

    private EducationLevel ParseEducationLevel(string level)
    {
        return level.ToLower() switch
        {
            "bachiller" => EducationLevel.Bachiller,
            "tecnico" or "técnico" => EducationLevel.Tecnico,
            "tecnologo" or "tecnólogo" => EducationLevel.Tecnologo,
            "profesional" => EducationLevel.Profesional,
            "especializacion" or "especialización" => EducationLevel.Especializacion,
            "maestria" or "maestría" => EducationLevel.Maestria,
            _ => EducationLevel.Bachiller
        };
    }

    private int MapDepartmentNameToId(string departmentName)
    {
        return departmentName.ToLower() switch
        {
            "logística" or "logistica" => 1,
            "marketing" => 2,
            "operaciones" => 3,
            "recursos humanos" => 4,
            "tecnología" or "tecnologia" => 5,
            _ => 1
        };
    }
}
