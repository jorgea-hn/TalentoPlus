namespace TalentoPlus.Domain.Interfaces;

public interface IAiService
{
    Task<string> ProcessNaturalLanguageQueryAsync(string query);
}
