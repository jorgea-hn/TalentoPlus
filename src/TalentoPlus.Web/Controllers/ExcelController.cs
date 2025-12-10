using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using TalentoPlus.Application.Files.Commands.ImportEmployeesFromExcel;
using TalentoPlus.Application.Pdf.Commands.GenerateEmployeePdf;

namespace TalentoPlus.Web.Controllers;

[Authorize]
public class ExcelController : Controller
{
    private readonly IMediator _mediator;

    public ExcelController(IMediator mediator)
    {
        _mediator = mediator;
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
            ModelState.AddModelError("", "Por favor seleccione un archivo Excel");
            return View();
        }

        using var stream = file.OpenReadStream();
        var command = new ImportEmployeesFromExcelCommand(file);
        var result = await _mediator.Send(command);

        TempData["ImportResult"] = $"Importación completada: {result.Created} creados, {result.Updated} actualizados, {result.Failed} fallidos";
        
        return RedirectToAction("Index", "Employee");
    }

    [HttpGet]
    public async Task<IActionResult> GeneratePdf(int id)
    {
        var command = new GenerateEmployeePdfCommand(id);
        var pdfBytes = await _mediator.Send(command);

        if (pdfBytes == null)
        {
            return NotFound();
        }

        return File(pdfBytes, "application/pdf", $"HojaDeVida_{id}.pdf");
    }
}
