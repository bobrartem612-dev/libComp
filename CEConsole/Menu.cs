using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly Repository _repo;

    public Menu(Repository repo)
    {
        _repo = repo;
    }

    public void Run()
    {
        bool running = true;
        while (running)
        {
            ViewUtils.PrintHeader("Менеджмент компаний и сотрудников");
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистка всех данных");
            Console.WriteLine("5. Выход");

            int choice = ConsoleInput.ReadInt("\nВыберите пункт: ");
            switch (choice)
            {
                case 1: CompanyMenu(); break;
                case 2: EmployeeMenu(); break;
                case 3: ViewUtils.PrintAllData(_repo); break;
                case 4: ClearAllData(); break;
                case 5: running = false; break;
                default:
                    ViewUtils.PrintError("Неверный пункт меню.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private void CompanyMenu()
    {
        bool back = false;
        while (!back)
        {
            ViewUtils.PrintHeader("Управление компаниями");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Показать список компаний");
            Console.WriteLine("3. Обновить компанию");
            Console.WriteLine("4. Удалить компанию");
            Console.WriteLine("5. Назад");

            int choice = ConsoleInput.ReadInt("\nВыберите пункт: ");
            switch (choice)
            {
                case 1:
                    string? name = ConsoleInput.ReadString("Введите название компании: ");
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        ViewUtils.PrintError("Название не может быть пустым.");
                    }
                    else
                    {
                        _repo.AddCompany(name);
                        ViewUtils.PrintMessage("Компания добавлена.");
                    }
                    Console.ReadKey();
                    break;
                case 2:
                    ViewUtils.PrintHeader("Список компаний");
                    foreach (var c in _repo.GetCompanies()) ViewUtils.PrintCompanyInfo(c);
                    Console.ReadKey();
                    break;
                case 3:
                    int idToUpdate = ConsoleInput.ReadInt("Введите ID компании для обновления: ");
                    var companyToUpdate = _repo.GetCompany(idToUpdate);
                    if (companyToUpdate != null)
                    {
                        string? newName = ConsoleInput.ReadString("Введите новое название: ");
                        if (!string.IsNullOrWhiteSpace(newName))
                        {
                            _repo.UpdateCompany(new Company(newName, companyToUpdate.Id));
                            ViewUtils.PrintMessage("Обновлено.");
                        }
                    }
                    else ViewUtils.PrintError("Компания не найдена.");
                    Console.ReadKey();
                    break;
                case 4:
                    int idToDelete = ConsoleInput.ReadInt("Введите ID компании для удаления: ");
                    var companyToDelete = _repo.GetCompany(idToDelete);
                    if (companyToDelete != null)
                    {
                        if (ConsoleInput.Confirm($"Удалить компанию '{companyToDelete.Name}' и всех её сотрудников? (y/n): "))
                        {
                            _repo.RemoveCompany(companyToDelete);
                            ViewUtils.PrintMessage("Компания удалена.");
                        }
                        else ViewUtils.PrintMessage("Действие отменено.");
                    }
                    else ViewUtils.PrintError("Компания не найдена.");
                    Console.ReadKey();
                    break;
                case 5: back = true; break;
            }
        }
    }

    private void EmployeeMenu()
    {
        bool back = false;
        while (!back)
        {
            ViewUtils.PrintHeader("Управление сотрудниками");
            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Показать сотрудников");
            Console.WriteLine("3. Обновить сотрудника");
            Console.WriteLine("4. Удалить сотрудника");
            Console.WriteLine("5. Назад");

            int choice = ConsoleInput.ReadInt("\nВыберите пункт: ");
            switch (choice)
            {
                case 1:
                    int compId = ConsoleInput.ReadInt("Введите ID компании: ");
                    var company = _repo.GetCompany(compId);
                    if (company == null)
                    {
                        ViewUtils.PrintError("Компания не найдена.");
                    }
                    else
                    {
                        string? empName = ConsoleInput.ReadString("Введите имя сотрудника: ");
                        if (!string.IsNullOrWhiteSpace(empName))
                        {
                            _repo.AddEmployee(empName, company);
                            ViewUtils.PrintMessage("Сотрудник добавлен.");
                        }
                        else ViewUtils.PrintError("Имя не может быть пустым.");
                    }
                    Console.ReadKey();
                    break;
                case 2:
                    int cid = ConsoleInput.ReadInt("Введите ID компании для просмотра сотрудников: ");
                    var targetCompany = _repo.GetCompany(cid);
                    if (targetCompany != null)
                    {
                        ViewUtils.PrintHeader($"Сотрудники компании {targetCompany.Name}");
                        foreach (var e in targetCompany.Employees) ViewUtils.PrintEmployeeInfo(e);
                    }
                    else ViewUtils.PrintError("Компания не найдена.");
                    Console.ReadKey();
                    break;
                case 3:
                    int cidUpd = ConsoleInput.ReadInt("Введите ID компании: ");
                    var compUpd = _repo.GetCompany(cidUpd);
                    if (compUpd != null)
                    {
                        int eidUpd = ConsoleInput.ReadInt("Введите ID сотрудника: ");
                        var empUpd = _repo.GetEmployee(eidUpd, cidUpd);
                        if (empUpd != null)
                        {
                            string? newName = ConsoleInput.ReadString("Введите новое имя: ");
                            if (!string.IsNullOrWhiteSpace(newName))
                            {
                                empUpd.Name = newName;
                                ViewUtils.PrintMessage("Сотрудник обновлен.");
                            }
                        }
                        else ViewUtils.PrintError("Сотрудник не найден.");
                    }
                    else ViewUtils.PrintError("Компания не найдена.");
                    Console.ReadKey();
                    break;
                case 4:
                    int cidDel = ConsoleInput.ReadInt("Введите ID компании: ");
                    var compDel = _repo.GetCompany(cidDel);
                    if (compDel != null)
                    {
                        int eidDel = ConsoleInput.ReadInt("Введите ID сотрудника для удаления: ");
                        var empDel = _repo.GetEmployee(eidDel, cidDel);
                        if (empDel != null)
                        {
                            if (ConsoleInput.Confirm())
                            {
                                _repo.RemoveEmployee(empDel, compDel);
                                ViewUtils.PrintMessage("Сотрудник удален.");
                            }
                            else ViewUtils.PrintMessage("Действие отменено.");
                        }
                        else ViewUtils.PrintError("Сотрудник не найден.");
                    }
                    else ViewUtils.PrintError("Компания не найдена.");
                    Console.ReadKey();
                    break;
                case 5: back = true; break;
            }
        }
    }

    private void ClearAllData()
    {
        if (ConsoleInput.Confirm("Вы уверены, что хотите удалить ВСЕ данные? (y/n): "))
        {
            _repo.Context.Companies.Clear();
            ViewUtils.PrintMessage("Все данные очищены.");
        }
        else
        {
            ViewUtils.PrintMessage("Действие отменено.");
        }
        Console.ReadKey();
    }
}