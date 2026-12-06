using libCompEmp;

namespace CEConsole;

public static class ViewUtils
{
    public static void PrintHeader(string title)
    {
        Console.Clear();
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine($"  {title}");
        Console.WriteLine("═══════════════════════════════════════");
    }

    public static void PrintSeparator()
    {
        Console.WriteLine("---------------------------------------");
    }

    public static void PrintMessage(string message)
    {
        Console.WriteLine(message);
    }

    public static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void PrintCompanyInfo(Company company)
    {
        Console.WriteLine($"[ID: {company.Id}] {company.Name} (сотрудников: {company.Employees.Count})");
    }

    public static void PrintEmployeeInfo(Employee employee)
    {
        string companyName = employee.Company?.Name ?? "Удалена";
        Console.WriteLine($"[Emp.ID: {employee.Id}] {employee.Name} → Компания: [{companyName}]");
    }

    public static void PrintAllData(Repository repo)
    {
        PrintHeader("Просмотр данных");
        var companies = repo.GetCompanies().ToList();

        Console.WriteLine($"Всего компаний: {companies.Count}");

        foreach (var comp in companies)
        {
            PrintCompanyInfo(comp);
            foreach (var emp in comp.Employees)
            {
                PrintEmployeeInfo(emp);
            }
        }
        PrintSeparator();
        Console.WriteLine("Нажмите любую клавишу для возврата...");
        Console.ReadKey();
    }
}