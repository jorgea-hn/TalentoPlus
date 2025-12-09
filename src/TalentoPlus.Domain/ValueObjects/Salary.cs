namespace TalentoPlus.Domain.ValueObjects;

public record Salary(decimal Value)
{
    public static Salary Create(decimal value)
    {
        if (value < 0)
            throw new ArgumentException("Invalid salary");

        return new Salary(value);
    }
}