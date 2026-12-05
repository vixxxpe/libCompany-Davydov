namespace libCompEmp.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void FullScenario_CompaniesAndEmployees_AreConsistentAcrossContextFactoryAndRepository()
    {
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var tech = repo.AddCompany("TechCorp")!;
        var soft = repo.AddCompany("SoftStudio")!;

        var ivan = repo.AddEmployee("Ivan", tech)!;
        var maria = repo.AddEmployee("Maria", tech.Id)!;
        var alex = repo.AddEmployee("Alex", soft)!;

        Assert.Equal(2, context.Companies.Count);
        Assert.Contains(tech, context.Companies);
        Assert.Contains(soft, context.Companies);

        Assert.Same(tech, repo.GetCompany(1));
        Assert.Same(soft, repo.GetCompany(2));

        Assert.Equal(tech.Id, ivan.CompanyId);
        Assert.Equal(tech.Id, maria.CompanyId);
        Assert.Equal(soft.Id, alex.CompanyId);
        Assert.Same(tech, ivan.Company);
        Assert.Same(soft, alex.Company);

        Assert.Same(ivan, repo.GetEmployee(1, tech.Id));
        Assert.Same(maria, repo.GetEmployee(2, tech.Id));
        Assert.Same(alex, repo.GetEmployee(1, soft.Id));

        Assert.Equal(2, repo.GetEmployees(tech).Count());
        Assert.Single(repo.GetEmployees(soft));
        Assert.DoesNotContain(alex, repo.GetEmployees(tech));
    }

    [Fact]
    public void RemoveCompany_CascadesToEmployees()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        repo.FactoryRegistration(new CEFactory(repo));

        var company = repo.AddCompany("CascadeCompany")!;
        var emp1 = repo.AddEmployee("Employee 1", company)!;
        var emp2 = repo.AddEmployee("Employee 2", company)!;

        repo.RemoveCompany(company);

        Assert.Null(repo.GetCompany(company.Id));
        Assert.Null(repo.GetEmployee(emp1.Id, company.Id));
        Assert.Null(emp1.Company);
        Assert.Null(emp2.Company);
        Assert.Empty(context.Companies);
    }

    [Fact]
    public void RemoveCompany_DoesNotAffectOtherCompanies()
    {
        var repo = new Repository(new ApplicationContext());
        repo.FactoryRegistration(new CEFactory(repo));
        var a = repo.AddCompany("A")!;
        var b = repo.AddCompany("B")!;
        var bEmp = repo.AddEmployee("Bob", b)!;

        repo.RemoveCompany(a);

        Assert.Same(b, repo.GetCompany(b.Id));
        Assert.Same(bEmp, repo.GetEmployee(bEmp.Id, b.Id));
        Assert.Same(b, bEmp.Company);
    }

    [Fact]
    public void ClearContext_RemovesAllCompanies()
    {
        var repo = new Repository(new ApplicationContext());
        repo.FactoryRegistration(new CEFactory(repo));
        repo.AddCompany("A");
        repo.AddCompany("B");

        repo.Context.Companies.Clear();

        Assert.Empty(repo.GetCompanies());
    }
}
