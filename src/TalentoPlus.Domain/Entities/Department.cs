namespace TalentoPlus.Domain.Entities;

public class Department
{
    public int Id { get; private set; }
    public string Name { get; private set; }

    public ICollection<Employee>? Employees { get; private set; }

    private Department() { }

    public Department(string name)
    {
        Name = name;
    }
}