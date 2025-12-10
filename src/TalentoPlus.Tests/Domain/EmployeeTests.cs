using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Enums;
using TalentoPlus.Domain.ValueObjects;
using Xunit;

namespace TalentoPlus.Tests.Domain;

public class EmployeeTests
{
    [Fact]
    public void CreateEmployee_ShouldInitializeCorrectly()
    {
        // Arrange
        var doc = new DocumentNumber("123456789");
        var email = new Email("test@test.com");
        var phone = new PhoneNumber("3001234567");
        var salary = new Salary(1000000);

        // Act
        var employee = new Employee(
            doc, "John", "Doe", email, phone, "Address", 
            DateTime.Now.AddYears(-25), DateTime.Now, "Developer", 
            salary, EmployeeStatus.Active, EducationLevel.Profesional, 
            "Profile", 1);

        // Assert
        Assert.Equal("John", employee.FirstName);
        Assert.Equal("Doe", employee.LastName);
        Assert.Equal("123456789", employee.DocumentNumber.Value);
        Assert.Equal(EmployeeStatus.Active, employee.Status);
    }

    [Fact]
    public void SetPassword_ShouldUpdatePasswordHash()
    {
        // Arrange
        var employee = new Employee(
            new DocumentNumber("123"), "John", "Doe", new Email("t@t.com"), 
            new PhoneNumber("123"), "Addr", DateTime.Now, DateTime.Now, "Dev", 
            new Salary(100), EmployeeStatus.Active, EducationLevel.Bachiller, "Prof", 1);

        // Act
        employee.SetPassword("hashed_password");

        // Assert
        Assert.True(employee.HasPassword());
        Assert.Equal("hashed_password", employee.PasswordHash);
    }
}
