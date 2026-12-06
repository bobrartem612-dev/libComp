using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class EmployeeTests
{
    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var company = new Company("C1", 1);
        context.Companies.Add(company);
        var result = repo.AddEmployee("Ivan", company);
        Assert.Null(result);
    }

    [Fact]
    public void AddEmployee_ByCompanyObject_CreatesAndLinks()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("C1")!;
        var employee = repo.AddEmployee("Ivan", company);
        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Same(company, employee.Company);
        Assert.Contains(employee, company.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompanyId_CreatesAndLinks()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("C1")!;
        var employee = repo.AddEmployee("Petrov", company.Id);
        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Contains(employee, company.Employees);
    }

    [Fact]
    public void AddMultipleEmployees_GeneratesCorrectIds()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("C1")!;
        var e1 = repo.AddEmployee("E1", company);
        var e2 = repo.AddEmployee("E2", company);
        Assert.Equal(1, e1!.Id);
        Assert.Equal(2, e2!.Id);
    }

    [Fact]
    public void GetEmployees_ReturnsCompanyEmployees()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("C1")!;
        repo.AddEmployee("E1", company);
        repo.AddEmployee("E2", company);
        var employees = repo.GetEmployees(company);
        Assert.Equal(2, employees.Count());
    }

    [Fact]
    public void GetEmployee_ValidIds_ReturnsEmployee()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("C1")!;
        var emp = repo.AddEmployee("E1", company)!;
        var result = repo.GetEmployee(emp.Id, company.Id);
        Assert.Same(emp, result);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(-1, -1)]
    public void GetEmployee_InvalidIds_ReturnsNull(int empId, int compId)
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var result = repo.GetEmployee(empId, compId);
        Assert.Null(result);
    }

    [Fact]
    public void UpdateEmployee_UpdatesNameAndKeepsId()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("C1")!;
        var emp = repo.AddEmployee("OldName", company)!;
        var updatedEmp = new Employee("NewName", emp.Id, company);
        var result = repo.UpdateEmployee(updatedEmp, company);
        Assert.NotNull(result);
        Assert.Equal("NewName", result.Name);
        Assert.Equal(emp.Id, result.Id);
    }

    [Fact]
    public void RemoveEmployee_RemovesFromCompany()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("C1")!;
        var emp = repo.AddEmployee("E1", company)!;
        repo.RemoveEmployee(emp, company);
        Assert.DoesNotContain(emp, company.Employees);
    }
}