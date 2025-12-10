namespace TalentoPlus.Domain.ValueObjects;

public record Salary(decimal Amount)
{
    public static Salary Create(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Invalid salary");

        return new Salary(amount);
    }
}