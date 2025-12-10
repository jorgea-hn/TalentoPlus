namespace TalentoPlus.Application.Pdf.Commands.GenerateEmployeePdf;

public record EmployeePdfDto(
    string FullName,
    string Document,
    string Email,
    string Phone,
    string Address,
    string Position,
    decimal Salary,
    string Status,
    string EducationLevel,
    string ProfessionalProfile,
    string DepartmentName
);