using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Infrastructure.Services;

public class GeminiAiService : IAiService
{
    private readonly IConfiguration _configuration;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly HttpClient _httpClient;

    public GeminiAiService(
        IConfiguration configuration, 
        IEmployeeRepository employeeRepository,
        HttpClient httpClient)
    {
        _configuration = configuration;
        _employeeRepository = employeeRepository;
        _httpClient = httpClient;
    }

    public async Task<string> ProcessNaturalLanguageQueryAsync(string query)
    {
        var apiKey = _configuration["Gemini:ApiKey"];
        
        if (string.IsNullOrEmpty(apiKey))
        {
            Console.WriteLine("Gemini API Key is missing or empty.");
            return "Error: Gemini API key no configurada. Por favor configure la variable de entorno Gemini:ApiKey";
        }
        
        Console.WriteLine($"Gemini API Key found. Length: {apiKey.Length}. Prefix: {apiKey.Substring(0, Math.Min(5, apiKey.Length))}...");

        try
        {
            // Get database statistics
            var totalEmployees = await _employeeRepository.GetTotalCountAsync();
            var activeCount = await _employeeRepository.GetCountByStatusAsync(1);
            var inactiveCount = await _employeeRepository.GetCountByStatusAsync(2);
            var vacationCount = await _employeeRepository.GetCountByStatusAsync(3);
            
            var logisticaCount = await _employeeRepository.GetCountByDepartmentAsync(1);
            var marketingCount = await _employeeRepository.GetCountByDepartmentAsync(2);
            var operacionesCount = await _employeeRepository.GetCountByDepartmentAsync(3);
            var recursosHumanosCount = await _employeeRepository.GetCountByDepartmentAsync(4);
            var tecnologiaCount = await _employeeRepository.GetCountByDepartmentAsync(5);

            // Get all employees for context
            var employees = await _employeeRepository.GetAllAsync();
            var employeeList = employees.Select(e => new 
            {
                Nombre = $"{e.FirstName} {e.LastName}",
                Documento = e.DocumentNumber.Value,
                Cargo = e.Position,
                Departamento = e.Department?.Name ?? "N/A",
                Estado = e.Status.ToString(),
                Salario = e.Salary.Amount,
                FechaIngreso = e.HiringDate.ToString("yyyy-MM-dd")
            }).ToList();

            var employeesJson = JsonSerializer.Serialize(employeeList);

            // Build context for AI
            var context = $@"
Eres un asistente de análisis de datos y recursos humanos para TalentoPlus S.A.S.
Tienes acceso a la base de datos completa de empleados en formato JSON.

Datos actuales del sistema:
- Total de empleados: {totalEmployees}
- Empleados activos: {activeCount}
- Empleados inactivos: {inactiveCount}
- Empleados en vacaciones: {vacationCount}

Lista detallada de empleados (JSON):
{employeesJson}

Pregunta del usuario: {query}

Instrucciones:
1. Responde de manera clara, profesional y concisa.
2. Usa la lista de empleados para responder preguntas específicas como '¿Quién es el gerente?', '¿Cuántos ganan más de X?', '¿Quiénes están en Tecnología?', etc.
3. Si la respuesta requiere cálculos (promedios, sumas), hazlos basándote en los datos proporcionados.
4. Si no encuentras la información en los datos, dilo honestamente.
";

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = context }
                        }
                    }
                }
            };

            var jsonContent = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(
    $"https://generativelanguage.googleapis.com/v1beta/models/gemini-flash-latest:generateContent?key={apiKey}",
    content
);


            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Gemini API Error: {response.StatusCode} - {errorContent}");
                return $"Error al consultar Gemini API: {response.StatusCode}. Detalles: {errorContent}";
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Gemini API Response: {responseContent}"); // Log success too for debugging
            var jsonResponse = JsonDocument.Parse(responseContent);
            
            var textResponse = jsonResponse.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return textResponse ?? "No se pudo obtener respuesta";
        }
        catch (Exception ex)
        {
            return $"Error al procesar la consulta: {ex.Message}";
        }
    }
}
