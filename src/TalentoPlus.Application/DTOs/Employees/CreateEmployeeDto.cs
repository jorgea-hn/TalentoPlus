namespace TalentoPlus.Application.DTOs;

public class CreateEmployeeDto
{
    public string Document { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public DateTime BirthDate { get; set; }
    public DateTime HireDate { get; set; }
    public string Position { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public string Status { get; set; } = "Active";
    public string EducationLevel { get; set; } = "HighSchool";
    public string? ProfessionalProfile { get; set; }
    public int DepartmentId { get; set; }
}