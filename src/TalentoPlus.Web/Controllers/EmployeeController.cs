using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MediatR;
using TalentoPlus.Application.Employees.Commands;
using TalentoPlus.Application.Employees.Commands.CreateEmployee;
using TalentoPlus.Application.Employees.Queries.GetEmployees;
using TalentoPlus.Application.Employees.Queries;
using TalentoPlus.Application.Departments.Queries;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Domain.Enums;
using TalentoPlus.Application.Files.Commands.ImportEmployeesFromExcel;

namespace TalentoPlus.Web.Controllers;

[Authorize]
public class EmployeeController : Controller
{
    private readonly IMediator _mediator;

    public EmployeeController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index(string searchTerm, int pageNumber = 1)
    {
        ViewData["CurrentFilter"] = searchTerm;
        var employees = await _mediator.Send(new GetEmployeesQuery(searchTerm, pageNumber));
        return View(employees);
    }

    [HttpGet]
    public IActionResult Import()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Import(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            TempData["Error"] = "Por favor seleccione un archivo.";
            return View();
        }

        var command = new ImportEmployeesFromExcelCommand(file);
        var result = await _mediator.Send(command);

        if (result.Failed > 0)
        {
             TempData["Warning"] = $"Importación completada con advertencias. Creados: {result.Created}, Actualizados: {result.Updated}, Fallidos: {result.Failed}.";
        }
        else
        {
             TempData["Success"] = $"Importación exitosa. Creados: {result.Created}, Actualizados: {result.Updated}.";
        }
        
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> GeneratePdf(int id)
    {
        try
        {
            var pdfBytes = await _mediator.Send(new TalentoPlus.Application.Pdf.Commands.GenerateEmployeePdf.GenerateEmployeePdfCommand(id));
            return File(pdfBytes, "application/pdf", $"hoja_vida_{id}.pdf");
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateDepartmentsDropdown();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateEmployeeDto dto)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDepartmentsDropdown();
            return View(dto);
        }

        var command = new CreateEmployeeCommand(dto);
        await _mediator.Send(command);
        
        TempData["Success"] = "Empleado creado exitosamente";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var employee = await _mediator.Send(new GetEmployeeByIdQuery(id));
        if (employee == null)
            return NotFound();

        await PopulateDepartmentsDropdown();

        var dto = new UpdateEmployeeDto
        {
            DocumentNumber = employee.Document,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Phone = employee.Phone,
            Address = employee.Address,
            BirthDate = employee.BirthDate,
            HiringDate = employee.HiringDate,
            Position = employee.Position,
            Salary = employee.Salary,
            Status = employee.Status,
            EducationLevel = employee.EducationLevel,
            ProfessionalProfile = employee.ProfessionalProfile,
            DepartmentId = employee.DepartmentId
        };

        return View(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, UpdateEmployeeDto dto)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDepartmentsDropdown();
            return View(dto);
        }

        var command = new UpdateEmployeeCommand(id, dto);
        var result = await _mediator.Send(command);

        if (!result)
        {
            return NotFound();
        }

        TempData["Success"] = "Empleado actualizado exitosamente";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var employee = await _mediator.Send(new GetEmployeeByIdQuery(id));
        if (employee == null)
            return NotFound();

        return View(employee);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var command = new DeleteEmployeeCommand(id);
        var result = await _mediator.Send(command);

        if (!result)
        {
            return NotFound();
        }

        TempData["Success"] = "Empleado eliminado exitosamente";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDepartmentsDropdown()
    {
        var departments = await _mediator.Send(new GetAllDepartmentsQuery());
        ViewBag.Departments = new SelectList(departments, "Id", "Name");
        
        ViewBag.Statuses = new SelectList(Enum.GetValues(typeof(EmployeeStatus)).Cast<EmployeeStatus>()
            .Select(e => new { Value = e.ToString(), Text = e.ToString() }), "Value", "Text");
        
        ViewBag.EducationLevels = new SelectList(Enum.GetValues(typeof(EducationLevel)).Cast<EducationLevel>()
            .Select(e => new { Value = e.ToString(), Text = e.ToString() }), "Value", "Text");
    }
}
