using TalentoPlus.Domain.Entities;
using Xunit;

namespace TalentoPlus.Tests.Unit;

public class EmployeeEntityTests
{
    [Fact]
    public void Employee_SetPassword_ShouldStorePasswordHash()
    {
        // Arrange
        var employee = CreateTestEmployee();
        var passwordHash = "hashed_password_123";

        // Act
        employee.SetPassword(passwordHash);

        // Assert
        Assert.True(employee.HasPassword());
    }

    [Fact]
    public void Employee_HasPassword_ShouldReturnFalse_WhenNoPasswordSet()
    {
        // Arrange
        var employee = CreateTestEmployee();

        // Assert
        Assert.False(employee.HasPassword());
    }

    private Employee CreateTestEmployee()
    {
        return new Employee(
            new TalentoPlus.Domain.ValueObjects.DocumentNumber("1234567890"),
            "John",
            "Doe",
            new TalentoPlus.Domain.ValueObjects.Email("john@example.com"),
            new TalentoPlus.Domain.ValueObjects.PhoneNumber("+57 300 1234567"),
            "123 Test Street",
            new DateTime(1990, 1, 1),
            DateTime.Now,
            "Developer",
            new TalentoPlus.Domain.ValueObjects.Salary(5000000),
            TalentoPlus.Domain.Enums.EmployeeStatus.Active,
            TalentoPlus.Domain.Enums.EducationLevel.Profesional,
            "Test professional profile",
            1
        );
    }
}
