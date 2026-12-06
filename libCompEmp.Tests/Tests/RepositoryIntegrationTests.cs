using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void FullScenario_WorksCorrectly()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company1 = repo.AddCompany("Company A");
        var company2 = repo.AddCompany("Company B");

        var empA1 = repo.AddEmployee("A_Employee 1", company1!);
        var empA2 = repo.AddEmployee("A_Employee 2", company1!);
        var empB1 = repo.AddEmployee("B_Employee 1", company2!);

        Assert.Equal(2, context.Companies.Count);
        Assert.Contains(company1, context.Companies);
        Assert.Contains(company2, context.Companies);

        Assert.Equal(2, company1!.Employees.Count);
        Assert.Single(company2!.Employees);
        Assert.Same(company1, empA1!.Company);
        Assert.Same(company2, empB1!.Company);

        Assert.Same(company1, repo.GetCompany(company1.Id));
        Assert.Same(company2, repo.GetCompany(company2.Id));

        Assert.Same(empA1, repo.GetEmployee(empA1.Id, company1.Id));
        Assert.Same(empB1, repo.GetEmployee(empB1.Id, company2.Id));

        var employeesA = repo.GetEmployees(company1);
        Assert.Equal(2, employeesA.Count());
        Assert.Contains(empA1, employeesA);
        Assert.Contains(empA2, employeesA);
    }

    [Fact]
    public void RemoveCompany_WithEmployees_BreaksLinksAndRemoves()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("CascadeCompany")!;
        var emp1 = repo.AddEmployee("Employee 1", company)!;
        var emp2 = repo.AddEmployee("Employee 2", company)!;

        repo.RemoveCompany(company);

        Assert.Null(repo.GetCompany(company.Id));
        Assert.Null(repo.GetEmployee(emp1.Id, company.Id));
        Assert.Null(emp1.Company);
        Assert.Null(emp2.Company);
        Assert.Empty(company.Employees);
    }
}