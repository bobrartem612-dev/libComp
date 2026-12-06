using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class CompanyTests
{
    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var result = repo.AddCompany("TestCompany");
        Assert.Null(result);
    }

    [Fact]
    public void AddCompany_WithFactory_CreatesAndAddsToContext()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("TestCompany");
        Assert.NotNull(company);
        Assert.Equal(1, company.Id);
        Assert.Contains(company, context.Companies);
    }

    [Fact]
    public void AddMultipleCompanies_GeneratesCorrectIds()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var c1 = repo.AddCompany("C1");
        var c2 = repo.AddCompany("C2");
        var c3 = repo.AddCompany("C3");
        Assert.Equal(1, c1!.Id);
        Assert.Equal(2, c2!.Id);
        Assert.Equal(3, c3!.Id);
    }

    [Fact]
    public void GetCompanies_ReturnsAllCompanies()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("C1");
        repo.AddCompany("C2");
        var companies = repo.GetCompanies();
        Assert.Equal(2, companies.Count());
    }

    [Fact]
    public void GetCompany_ValidId_ReturnsCompany()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("C1");
        var result = repo.GetCompany(company!.Id);
        Assert.Same(company, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GetCompany_InvalidId_ReturnsNull(int id)
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var result = repo.GetCompany(id);
        Assert.Null(result);
    }

    [Fact]
    public void UpdateCompany_UpdatesNameAndKeepsId()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("OldName")!;
        var updatedInfo = new Company("NewName", company.Id);
        var result = repo.UpdateCompany(updatedInfo);
        Assert.NotNull(result);
        Assert.Equal("NewName", result.Name);
        Assert.Equal(company.Id, result.Id);
    }

    [Fact]
    public void RemoveCompany_RemovesFromContextAndDetachesEmployees()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("C1")!;
        var emp1 = repo.AddEmployee("E1", company)!;
        var emp2 = repo.AddEmployee("E2", company)!;
        int companyId = company.Id;
        repo.RemoveCompany(company);
        Assert.Null(repo.GetCompany(companyId));
        Assert.DoesNotContain(company, context.Companies);
        Assert.Empty(company.Employees);
        Assert.Null(emp1.Company);
        Assert.Null(emp2.Company);
    }
}