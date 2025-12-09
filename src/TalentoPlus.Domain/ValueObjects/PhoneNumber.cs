namespace TalentoPlus.Domain.ValueObjects;

public record PhoneNumber(string Value)
{
    public static PhoneNumber Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Invalid phone");

        return new PhoneNumber(value);
    }
};