namespace libCompEmp;

public class Company
{
    private string _name;

    public int Id { get; private set; }

    public string Name
    {
        get => _name;
        set => _name = ValidateName(value);
    }

    public List<Employee> Employees { get; set; }

    public Company(string name, int id)
    {
        _name = ValidateName(name);
        Id = id;
        Employees = new List<Employee>();
    }

    private static string ValidateName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty.", nameof(name));
        return name;
    }
}
