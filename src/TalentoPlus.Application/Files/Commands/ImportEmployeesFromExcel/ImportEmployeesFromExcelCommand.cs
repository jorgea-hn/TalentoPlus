using MediatR;
using Microsoft.AspNetCore.Http;

namespace TalentoPlus.Application.Files.Commands.ImportEmployeesFromExcel;

public record ImportEmployeesFromExcelCommand(IFormFile File) : IRequest<ImportResultDto>;