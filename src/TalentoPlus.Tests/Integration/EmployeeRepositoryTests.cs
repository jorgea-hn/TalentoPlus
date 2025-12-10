using Microsoft.EntityFrameworkCore;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Enums;
using TalentoPlus.Domain.ValueObjects;
using TalentoPlus.Infrastructure.Data;
using TalentoPlus.Infrastructure.Repositories;
using Xunit;

namespace TalentoPlus.Tests.Integration;

public class EmployeeRepositoryTests
{
    private ApplicationDbContext GetDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task AddAsync_ShouldAddEmployeeToDatabase()
    {
        // Arrange
        using var context = GetDbContext();
        var repository = new EmployeeRepository(context);
        var employee = new Employee(
            new DocumentNumber("999"), "Int", "Test", new Email("int@test.com"), 
            new PhoneNumber("999"), "Addr", DateTime.Now, DateTime.Now, "Tester", 
            new Salary(500), EmployeeStatus.Active, EducationLevel.Tecnico, "Prof", 1);

        // Act
        await repository.AddAsync(employee);

        // Assert
        var saved = await context.Employees.FirstOrDefaultAsync(e => e.DocumentNumber.Value == "999");
        Assert.NotNull(saved);
        Assert.Equal("Int", saved.FirstName);
    }

    [Fact]
    public async Task GetTotalCountAsync_ShouldReturnCorrectCount()
    {
        // Arrange
        using var context = GetDbContext();
        var repository = new EmployeeRepository(context);
        
        await repository.AddAsync(new Employee(
            new DocumentNumber("1"), "A", "A", new Email("a@a.com"), new PhoneNumber("1"), "", DateTime.Now, DateTime.Now, "", new Salary(1), EmployeeStatus.Active, EducationLevel.Bachiller, "", 1));
        
        await repository.AddAsync(new Employee(
            new DocumentNumber("2"), "B", "B", new Email("b@b.com"), new PhoneNumber("2"), "", DateTime.Now, DateTime.Now, "", new Salary(1), EmployeeStatus.Active, EducationLevel.Bachiller, "", 1));

        // Act
        var count = await repository.GetTotalCountAsync();

        // Assert
        Assert.Equal(2, count);
    }
}
