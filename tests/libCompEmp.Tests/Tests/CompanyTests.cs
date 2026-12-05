namespace libCompEmp.Tests;

public class CompanyTests
{
    private static Repository CreateRepoWithFactory()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        repo.FactoryRegistration(new CEFactory(repo));
        return repo;
    }

    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        // Arrange
        var repo = new Repository(new ApplicationContext());

        // Act
        var result = repo.AddCompany("Test");

        // Assert
        Assert.Null(result);
        Assert.Empty(repo.Context.Companies);
    }

    [Fact]
    public void AddCompany_WithFactory_CreatesCompanyWithId1AndAddsToContext()
    {
        // Arrange
        var repo = CreateRepoWithFactory();

        // Act
        var result = repo.AddCompany("Test");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result!.Id);
        Assert.Equal("Test", result.Name);
        Assert.Contains(result, repo.Context.Companies);
    }

    [Fact]
    public void AddCompany_Multiple_AssignsSequentialIds()
    {
        // Arrange
        var repo = CreateRepoWithFactory();

        // Act
        var c1 = repo.AddCompany("A")!;
        var c2 = repo.AddCompany("B")!;
        var c3 = repo.AddCompany("C")!;

        // Assert
        Assert.Equal(new[] { 1, 2, 3 }, new[] { c1.Id, c2.Id, c3.Id });
    }

    [Fact]
    public void AddCompany_AfterRemovingLast_UsesMaxIdPlusOne()
    {
        // Arrange
        var repo = CreateRepoWithFactory();
        repo.AddCompany("A");
        var b = repo.AddCompany("B")!;
        repo.AddCompany("C");
        repo.RemoveCompany(b);

        // Act
        var d = repo.AddCompany("D")!;

        // Assert (Max(1,3) + 1)
        Assert.Equal(4, d.Id);
    }

    [Fact]
    public void GetCompanies_ReturnsAllCompanies()
    {
        // Arrange
        var repo = CreateRepoWithFactory();
        repo.AddCompany("A");
        repo.AddCompany("B");

        // Act
        var result = repo.GetCompanies().ToList();

        // Assert
        Assert.NotEmpty(result);
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetCompanies_ReturnsCopy_ModifyingItDoesNotAffectContext()
    {
        // Arrange
        var repo = CreateRepoWithFactory();
        repo.AddCompany("A");

        // Act
        var list = (List<Company>)repo.GetCompanies();
        list.Clear();

        // Assert
        Assert.Single(repo.Context.Companies);
    }

    [Fact]
    public void GetCompany_ById_ReturnsSameCompany()
    {
        // Arrange
        var repo = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;

        // Act
        var result = repo.GetCompany(company.Id);

        // Assert
        Assert.Same(company, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(999)]
    public void GetCompany_InvalidOrMissingId_ReturnsNull(int id)
    {
        // Arrange
        var repo = CreateRepoWithFactory();
        repo.AddCompany("A");

        // Act
        var result = repo.GetCompany(id);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void UpdateCompany_ChangesNameAndKeepsId()
    {
        // Arrange
        var repo = CreateRepoWithFactory();
        var company = repo.AddCompany("Old")!;
        var update = new Company("New", company.Id);

        // Act
        var result = repo.UpdateCompany(update);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New", result!.Name);
        Assert.Equal(company.Id, result.Id);
        Assert.Same(company, result);
    }

    [Fact]
    public void UpdateCompany_NotFound_ReturnsNull()
    {
        // Arrange
        var repo = CreateRepoWithFactory();

        // Act
        var result = repo.UpdateCompany(new Company("X", 42));

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void UpdateCompany_Null_ThrowsArgumentNullException()
    {
        var repo = CreateRepoWithFactory();
        Assert.Throws<ArgumentNullException>(() => repo.UpdateCompany(null!));
    }

    [Fact]
    public void RemoveCompany_RemovesCompanyAndDetachesEmployees()
    {
        // Arrange
        var repo = CreateRepoWithFactory();
        var company = repo.AddCompany("A")!;
        var e1 = repo.AddEmployee("Ivan", company)!;
        var e2 = repo.AddEmployee("Petr", company)!;

        // Act
        repo.RemoveCompany(company);

        // Assert
        Assert.DoesNotContain(company, repo.Context.Companies);
        Assert.Null(repo.GetCompany(company.Id));
        Assert.Null(e1.Company);
        Assert.Null(e2.Company);
        Assert.Empty(company.Employees);
    }

    [Fact]
    public void RemoveCompany_Null_DoesNotThrow()
    {
        var repo = CreateRepoWithFactory();
        var ex = Record.Exception(() => repo.RemoveCompany(null!));
        Assert.Null(ex);
    }

    [Fact]
    public void AddCompanies_ReplacesContentAndReturnsCount()
    {
        // Arrange
        var repo = CreateRepoWithFactory();
        repo.AddCompany("Old");
        var list = new List<Company> { new("A", 1), new("B", 2) };

        // Act
        var count = repo.AddCompanies(list);

        // Assert
        Assert.Equal(2, count);
        Assert.Equal(2, repo.Context.Companies.Count);
        Assert.DoesNotContain(repo.Context.Companies, c => c.Name == "Old");
    }

    [Fact]
    public void AddCompanies_EmptyList_ClearsAndReturnsZero()
    {
        var repo = CreateRepoWithFactory();
        repo.AddCompany("Old");

        var count = repo.AddCompanies(new List<Company>());

        Assert.Equal(0, count);
        Assert.Empty(repo.Context.Companies);
    }

    [Fact]
    public void AddCompanies_Null_ThrowsArgumentNullException()
    {
        var repo = CreateRepoWithFactory();
        Assert.Throws<ArgumentNullException>(() => repo.AddCompanies(null!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CompanyConstructor_InvalidName_ThrowsArgumentException(string? name)
    {
        Assert.Throws<ArgumentException>(() => new Company(name!, 1));
    }

    [Fact]
    public void CompanyConstructor_ValidName_InitializesEmptyEmployees()
    {
        var company = new Company("Valid", 7);

        Assert.Equal(7, company.Id);
        Assert.Equal("Valid", company.Name);
        Assert.NotNull(company.Employees);
        Assert.Empty(company.Employees);
    }

    [Fact]
    public void CompanyName_SetInvalid_ThrowsArgumentException()
    {
        var company = new Company("Valid", 1);
        Assert.Throws<ArgumentException>(() => company.Name = " ");
    }

    [Fact]
    public void Factory_AfterDispose_ThrowsObjectDisposedException()
    {
        // Arrange
        var repo = new Repository(new ApplicationContext());
        var factory = new CEFactory(repo);
        factory.Dispose();

        // Act + Assert
        Assert.Throws<ObjectDisposedException>(() => factory.CreateCompany("X"));
    }

    [Fact]
    public void Dispose_CalledTwice_DoesNotThrow()
    {
        var context = new ApplicationContext();
        context.Dispose();
        var ex = Record.Exception(() => context.Dispose());
        Assert.Null(ex);
    }
}
