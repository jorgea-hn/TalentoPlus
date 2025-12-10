using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TalentoPlus.Application.DTOs;using TalentoPlus.Domain.Interfaces;
using TalentoPlus.Infrastructure.Authentication;
using TalentoPlus.Domain.ValueObjects;
using TalentoPlus.Domain.Enums;
using BCrypt.Net;

namespace TalentoPlus.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IEmailService _emailService;
    private readonly TokenService _tokenService;

    public AuthController(
        IEmployeeRepository employeeRepository,
        IEmailService emailService,
        TokenService tokenService)
    {
        _employeeRepository = employeeRepository;
        _emailService = emailService;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterEmployeeDto dto)
    {
        // Check if employee already exists
        var existingEmployee = await _employeeRepository.GetByDocumentAsync(dto.DocumentNumber);
        if (existingEmployee != null)
        {
            return BadRequest("Ya existe un empleado con este número de documento");
        }

        // Create employee
        var employee = new Domain.Entities.Employee(
            new DocumentNumber(dto.DocumentNumber),
            dto.FirstName,
            dto.LastName,
            new Email(dto.Email),
            new PhoneNumber(dto.Phone),
            dto.Address,
            DateTime.SpecifyKind(dto.BirthDate, DateTimeKind.Utc), // Ensure UTC
            DateTime.UtcNow, // Hiring date is now (UTC)
            dto.Position,
            new Salary(0), // Initial salary 0
            EmployeeStatus.Inactive, // Default to Inactive until approved
            EducationLevel.Profesional,
            dto.ProfessionalProfile,
            dto.DepartmentId
        );

        // Hash password
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        employee.SetPassword(passwordHash);

        await _employeeRepository.AddAsync(employee);

        // Send welcome email
        try
        {
            await _emailService.SendWelcomeEmailAsync(dto.Email, $"{dto.FirstName} {dto.LastName}");
        }
        catch (Exception ex)
        {
            // Log error but don't fail registration
            Console.WriteLine($"Error sending email: {ex.Message}");
        }

        return Ok(new { message = "Registro exitoso. Su cuenta está pendiente de aprobación. Recibirá un correo de confirmación." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        // Find employee by document and email
        var employee = await _employeeRepository.GetByDocumentAsync(dto.DocumentNumber);
        
        if (employee == null || employee.Email.Value != dto.Email)
        {
            return Unauthorized("Credenciales inválidas");
        }

        if (!employee.HasPassword())
        {
            return BadRequest("Esta cuenta no tiene contraseña configurada. Por favor contacte a RRHH.");
        }

        if (employee.Status != EmployeeStatus.Active)
        {
            return Unauthorized("Su cuenta aún no ha sido activada por el administrador.");
        }

        // Verify password
        if (!BCrypt.Net.BCrypt.Verify(dto.Password, employee.PasswordHash))
        {
            return Unauthorized("Credenciales inválidas");
        }

        // Generate JWT token
        var token = _tokenService.GenerateToken(employee);

        return Ok(new AuthResponseDto
        {
            Token = token,
            EmployeeName = $"{employee.FirstName} {employee.LastName}",
            Email = employee.Email.Value
        });
    }
}
