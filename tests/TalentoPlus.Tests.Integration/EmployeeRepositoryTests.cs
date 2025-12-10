using Microsoft.EntityFrameworkCore;
using TalentoPlus.Infrastructure.Data;
using TalentoPlus.Infrastructure.Repositories;
using Xunit;

namespace TalentoPlus.Tests.Integration;

public class EmployeeRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly EmployeeRepository _repository;

    public EmployeeRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new EmployeeRepository(_context);
    }

    [Fact]
    public async Task GetTotalCountAsync_ShouldReturn_CorrectCount()
    {
        // Arrange
        var employee = CreateTestEmployee();
        await _repository.AddAsync(employee);

        // Act
        var count = await _repository.GetTotalCountAsync();

        // Assert
        Assert.Equal(1, count);
    }

    [Fact]
    public async Task GetByDocumentAsync_ShouldReturn_Employee()
    {
        // Arrange
        var employee = CreateTestEmployee();
        await _repository.AddAsync(employee);

        // Act
        var result = await _repository.GetByDocumentAsync("1234567890");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("John", result.FirstName);
    }

    private TalentoPlus.Domain.Entities.Employee CreateTestEmployee()
    {
        return new TalentoPlus.Domain.Entities.Employee(
            new TalentoPlus.Domain.ValueObjects.DocumentNumber("1234567890"),
            "John",
            "Doe",
            new TalentoPlus.Domain.ValueObjects.Email("john@test.com"),
            new TalentoPlus.Domain.ValueObjects.PhoneNumber("+57 300 1234567"),
            "123 Test St",
            new DateTime(1990, 1, 1),
            DateTime.Now,
            "Developer",
            new TalentoPlus.Domain.ValueObjects.Salary(5000000),
            TalentoPlus.Domain.Enums.EmployeeStatus.Active,
            TalentoPlus.Domain.Enums.EducationLevel.Profesional,
            "Test profile",
            1
        );
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
