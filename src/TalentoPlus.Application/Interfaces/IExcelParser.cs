using Microsoft.AspNetCore.Http;
using TalentoPlus.Application.DTOs;

namespace TalentoPlus.Application.Interfaces;

public interface IExcelParser
{
    
    Task<List<CreateEmployeeDto>> ParseAsync(IFormFile file);
}