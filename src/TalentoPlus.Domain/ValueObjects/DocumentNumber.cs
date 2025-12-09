namespace TalentoPlus.Domain.ValueObjects;

public record DocumentNumber(string Value)
{
    public static DocumentNumber Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Invalid document number");

        return new DocumentNumber(value);
    }
}