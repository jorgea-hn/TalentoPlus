using TalentoPlus.Domain.Enums;
using TalentoPlus.Domain.ValueObjects;

namespace TalentoPlus.Domain.Entities;

public class Employee
{
    public int Id { get; private set; }

    public DocumentNumber DocumentNumber { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }

    public Email Email { get; private set; }
    public PhoneNumber Phone { get; private set; }
    public string Address { get; private set; }

    public DateTime BirthDate { get; private set; }
    public DateTime HiringDate { get; private set; }

    public string Position { get; private set; }
    public Salary Salary { get; private set; }

    public EmployeeStatus Status { get; private set; }
    public EducationLevel EducationLevel { get; private set; }

    public string ProfessionalProfile { get; private set; }

    public int DepartmentId { get; private set; }
    public Department? Department { get; private set; }

    // For API authentication
    public string? PasswordHash { get; private set; }

    private Employee() { }

    public Employee(
        DocumentNumber documentNumber,
        string firstName,
        string lastName,
        Email email,
        PhoneNumber phone,
        string address,
        DateTime birthDate,
        DateTime hiringDate,
        string position,
        Salary salary,
        EmployeeStatus status,
        EducationLevel educationLevel,
        string professionalProfile,
        int departmentId)
    {
        DocumentNumber = documentNumber;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        Address = address;
        BirthDate = birthDate;
        HiringDate = hiringDate;
        Position = position;
        Salary = salary;
        Status = status;
        EducationLevel = educationLevel;
        ProfessionalProfile = professionalProfile;
        DepartmentId = departmentId;
    }
    
    
    public void Update(
        DocumentNumber documentNumber,
        string firstName,
        string lastName,
        Email email,
        PhoneNumber phone,
        string address,
        DateTime birthDate,
        DateTime hiringDate,
        string position,
        Salary salary,
        EmployeeStatus status,
        EducationLevel educationLevel,
        string professionalProfile,
        int departmentId)
    {
        DocumentNumber = documentNumber;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        Address = address;
        BirthDate = birthDate;
        HiringDate = hiringDate;
        Position = position;
        Salary = salary;
        Status = status;
        EducationLevel = educationLevel;
        ProfessionalProfile = professionalProfile;
        DepartmentId = departmentId;
    }

    public void SetPassword(string passwordHash)
    {
        PasswordHash = passwordHash;
    }

    public bool HasPassword()
    {
        return !string.IsNullOrEmpty(PasswordHash);
    }
}
