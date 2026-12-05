namespace libCompEmp.Tests;

public class EmployeeTests
{
    private static Repository CreateRepoWithFactory()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        repo.FactoryRegistration(new CEFactory(repo));
        return repo;
    }

    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        var repo = new Repository(new ApplicationContext());
        var company = new Company("A", 1);

        var result = repo.AddEmployee("Ivan", company);

        Assert.Null(result);
    }

    [Fact]
    public void AddEmployee_ByCompanyObject_CreatesAndLinksEmployee()
    {
        var repo = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;

        var employee = repo.AddEmployee("Ivan", company);

        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee!.CompanyId);
        Assert.Equal(company, employee.Company);
        Assert.Contains(employee, company.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompanyId_CreatesAndLinksEmployee()
    {
        var repo = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;

        var employee = repo.AddEmployee("Petrov", company.Id);

        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee!.CompanyId);
        Assert.Same(company, employee.Company);
        Assert.Contains(employee, company.Employees);
    }

    [Fact]
    public void AddEmployee_CompanyIdNotFound_ReturnsNull()
    {
        var repo = CreateRepoWithFactory();
        Assert.Null(repo.AddEmployee("Ivan", 999));
    }

    [Fact]
    public void AddEmployee_CompanyNotInContext_ReturnsNull()
    {
        var repo = CreateRepoWithFactory();
        var foreign = new Company("Foreign", 5);
        Assert.Null(repo.AddEmployee("Ivan", foreign));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AddEmployee_InvalidName_ReturnsNull(string? name)
    {
        var repo = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;

        Assert.Null(repo.AddEmployee(name!, company));
        Assert.Empty(company.Employees);
    }

    [Fact]
    public void AddEmployee_Multiple_AssignsSequentialIds()
    {
        var repo = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;

        var e1 = repo.AddEmployee("Ivan", company)!;
        var e2 = repo.AddEmployee("Maria", company)!;

        Assert.Equal(1, e1.Id);
        Assert.Equal(2, e2.Id);
    }

    [Fact]
    public void AddEmployee_IdsAreUniqueOnlyWithinCompany()
    {
        var repo = CreateRepoWithFactory();
        var c1 = repo.AddCompany("A")!;
        var c2 = repo.AddCompany("B")!;

        var e1 = repo.AddEmployee("Ivan", c1)!;
        var e2 = repo.AddEmployee("Alex", c2)!;

        Assert.Equal(1, e1.Id);
        Assert.Equal(1, e2.Id);
    }

    [Fact]
    public void GetEmployees_ReturnsAllEmployeesOfCompany()
    {
        var repo = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;
        repo.AddEmployee("Ivan", company);
        repo.AddEmployee("Maria", company);

        var result = repo.GetEmployees(company).ToList();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetEmployees_NullCompany_ReturnsEmpty()
    {
        var repo = CreateRepoWithFactory();
        Assert.Empty(repo.GetEmployees(null!));
    }

    [Fact]
    public void GetEmployee_ValidIds_ReturnsEmployee()
    {
        var repo = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;
        var employee = repo.AddEmployee("Ivan", company)!;

        var result = repo.GetEmployee(employee.Id, company.Id);

        Assert.Same(employee, result);
    }

    [Fact]
    public void GetEmployee_InvalidIds_ReturnsNull()
    {
        var repo = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;
        var employee = repo.AddEmployee("Ivan", company)!;

        Assert.Null(repo.GetEmployee(0, company.Id));
        Assert.Null(repo.GetEmployee(employee.Id, 0));
        Assert.Null(repo.GetEmployee(-1, -1));
        Assert.Null(repo.GetEmployee(employee.Id, 999));
        Assert.Null(repo.GetEmployee(999, company.Id));
    }

    [Fact]
    public void UpdateEmployee_ChangesNameAndKeepsId()
    {
        var repo = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;
        var employee = repo.AddEmployee("Old", company)!;
        var update = new Employee("New", employee.Id, company);

        var result = repo.UpdateEmployee(update, company);

        Assert.NotNull(result);
        Assert.Equal("New", result!.Name);
        Assert.Equal(employee.Id, result.Id);
        Assert.Same(employee, result);
    }

    [Fact]
    public void UpdateEmployee_NotFound_ReturnsNull()
    {
        var repo = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;

        var result = repo.UpdateEmployee(new Employee("X", 99, company), company);

        Assert.Null(result);
    }

    [Fact]
    public void UpdateEmployee_NullArguments_ThrowArgumentNullException()
    {
        var repo = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;
        var employee = new Employee("X", 1, company);

        Assert.Throws<ArgumentNullException>(() => repo.UpdateEmployee(null!, company));
        Assert.Throws<ArgumentNullException>(() => repo.UpdateEmployee(employee, null!));
    }

    [Fact]
    public void RemoveEmployee_RemovesFromCompanyCollection()
    {
        var repo = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;
        var employee = repo.AddEmployee("Ivan", company)!;

        repo.RemoveEmployee(employee, company);

        Assert.DoesNotContain(employee, company.Employees);
        Assert.Null(repo.GetEmployee(employee.Id, company.Id));
    }

    [Fact]
    public void RemoveEmployee_NotFound_DoesNotThrow()
    {
        var repo = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;
        var stranger = new Employee("Ghost", 77, company);

        var ex = Record.Exception(() => repo.RemoveEmployee(stranger, company));

        Assert.Null(ex);
    }

    [Fact]
    public void AddEmployees_ReplacesCompanyEmployeesAndReturnsCount()
    {
        var repo = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;
        repo.AddEmployee("Old", company);
        var list = new List<Employee>
        {
            new("Ivan", 1, company.Id),
            new("Maria", 2, company.Id)
        };

        var count = repo.AddEmployees(list, company);

        Assert.Equal(2, count);
        Assert.Equal(2, company.Employees.Count);
        Assert.All(company.Employees, e => Assert.Same(company, e.Company));
        Assert.DoesNotContain(company.Employees, e => e.Name == "Old");
    }

    [Fact]
    public void AddEmployees_EmptyList_ClearsAndReturnsZero()
    {
        var repo = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;
        repo.AddEmployee("Old", company);

        var count = repo.AddEmployees(new List<Employee>(), company);

        Assert.Equal(0, count);
        Assert.Empty(company.Employees);
    }

    [Fact]
    public void AddEmployees_NullArguments_ThrowArgumentNullException()
    {
        var repo = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;

        Assert.Throws<ArgumentNullException>(() => repo.AddEmployees(null!, company));
        Assert.Throws<ArgumentNullException>(() => repo.AddEmployees(new List<Employee>(), null!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void EmployeeConstructors_InvalidName_ThrowArgumentException(string? name)
    {
        var company = new Company("A", 1);

        Assert.Throws<ArgumentException>(() => new Employee(name!, 1, 1));
        Assert.Throws<ArgumentException>(() => new Employee(name!, 1, company));
    }

    [Fact]
    public void EmployeeConstructor_NullCompany_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new Employee("Ivan", 1, (Company)null!));
    }

    [Fact]
    public void EmployeeConstructor_ByCompanyId_LeavesCompanyNull()
    {
        var employee = new Employee("Ivan", 1, 5);

        Assert.Equal(5, employee.CompanyId);
        Assert.Null(employee.Company);
    }

    [Fact]
    public void Factory_CreateEmployeeAfterDispose_ThrowsObjectDisposedException()
    {
        var repo = new Repository(new ApplicationContext());
        var factory = new CEFactory(repo);
        factory.Dispose();

        Assert.Throws<ObjectDisposedException>(() => factory.CreateEmployee("Ivan", 1));
    }
}
