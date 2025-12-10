// Files/Commands/ImportEmployeesFromExcel/ImportResultDto.cs
namespace TalentoPlus.Application.Files.Commands.ImportEmployeesFromExcel;

public record ImportResultDto
{
    public int Created { get; set; } = 0;
    public int Updated { get; set; } = 0;
    public int Failed { get; set; } = 0;
    public List<string> Errors { get; set; } = new List<string>();
}