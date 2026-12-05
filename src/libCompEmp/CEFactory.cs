namespace libCompEmp;

public class CEFactory : IDisposable
{
    private readonly Repository _repo;
    private bool _disposed;

    public CEFactory(Repository repository)
    {
        _repo = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Company CreateCompany(string companyName)
    {
        ThrowIfDisposed();

        var companies = _repo.Context.Companies;
        int id = companies.Count == 0 ? 1 : companies.Max(c => c.Id) + 1;

        var company = new Company(companyName, id);
        companies.Add(company);
        return company;
    }

    public Employee? CreateEmployee(string employeeName, int companyId)
    {
        ThrowIfDisposed();

        var company = _repo.Context.Companies.FirstOrDefault(c => c.Id == companyId);
        return company is null ? null : CreateEmployee(employeeName, company);
    }

    public Employee? CreateEmployee(string employeeName, Company company)
    {
        ThrowIfDisposed();

        if (company is null || string.IsNullOrWhiteSpace(employeeName))
            return null;

        var owner = _repo.Context.Companies.FirstOrDefault(c => c.Id == company.Id);
        if (owner is null)
            return null;

        int id = owner.Employees.Count == 0 ? 1 : owner.Employees.Max(e => e.Id) + 1;

        var employee = new Employee(employeeName, id, owner);
        owner.Employees.Add(employee);
        return employee;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        GC.SuppressFinalize(this);
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
    }
}
