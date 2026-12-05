namespace libCompEmp;

public class Employee
{
    private string _name;

    public int Id { get; private set; }

    public string Name
    {
        get => _name;
        set => _name = ValidateName(value);
    }

    public int CompanyId { get; set; }

    public Company? Company { get; set; }

    public Employee(string name, int id, int companyId)
    {
        _name = ValidateName(name);
        Id = id;
        CompanyId = companyId;
    }

    public Employee(string name, int id, Company company)
    {
        if (company is null)
            throw new ArgumentNullException(nameof(company));

        _name = ValidateName(name);
        Id = id;
        CompanyId = company.Id;
        Company = company;
    }

    private static string ValidateName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty.", nameof(name));
        return name;
    }
}
