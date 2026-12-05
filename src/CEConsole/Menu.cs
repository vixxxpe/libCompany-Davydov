using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly Repository _repo;

    public Menu()
    {
        _repo = AppContextInitializer.CreateRepository();
    }

    public void Run()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Менеджмент компаний и сотрудников");
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистка всех данных");
            Console.WriteLine("5. Выход");

            switch (ConsoleInput.ReadInt("Выберите пункт: "))
            {
                case 1: CompaniesMenu(); break;
                case 2: EmployeesMenu(); break;
                case 3: ShowAllData(); break;
                case 4: ClearAllData(); break;
                case 5: return;
                default: Pause("Нет такого пункта меню."); break;
            }
        }
    }


    private void CompaniesMenu()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Управление компаниями");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Показать список компаний");
            Console.WriteLine("3. Обновить компанию");
            Console.WriteLine("4. Удалить компанию");
            Console.WriteLine("5. Назад");

            switch (ConsoleInput.ReadInt("Выберите пункт: "))
            {
                case 1: AddCompany(); break;
                case 2: ShowCompanies(); break;
                case 3: UpdateCompany(); break;
                case 4: RemoveCompany(); break;
                case 5: return;
                default: Pause("Нет такого пункта меню."); break;
            }
        }
    }

    private void AddCompany()
    {
        ViewUtils.PrintHeader("Добавление компании");
        var name = ConsoleInput.ReadString("Название компании: ");
        if (string.IsNullOrWhiteSpace(name))
        {
            Pause("Название не может быть пустым.", isError: true);
            return;
        }

        var company = _repo.AddCompany(name);
        if (company is null)
            Pause("Не удалось создать компанию.", isError: true);
        else
            Pause($"Компания создана: [ID: {company.Id}] {company.Name}");
    }

    private void ShowCompanies()
    {
        ViewUtils.PrintHeader("Список компаний");
        var companies = _repo.GetCompanies().ToList();
        if (companies.Count == 0)
        {
            Pause("Компаний пока нет.");
            return;
        }

        foreach (var company in companies)
            ViewUtils.PrintCompanyInfo(company);
        Pause();
    }

    private void UpdateCompany()
    {
        ViewUtils.PrintHeader("Обновление компании");
        var company = _repo.GetCompany(ConsoleInput.ReadInt("ID компании: "));
        if (company is null)
        {
            Pause("Компания не найдена.", isError: true);
            return;
        }

        var newName = ConsoleInput.ReadString($"Новое название (было «{company.Name}»): ");
        if (string.IsNullOrWhiteSpace(newName))
        {
            Pause("Название не может быть пустым. Действие отменено.", isError: true);
            return;
        }

        var updated = _repo.UpdateCompany(new Company(newName, company.Id));
        Pause(updated is null ? "Компания не найдена." : $"Компания обновлена: {updated.Name}",
              isError: updated is null);
    }

    private void RemoveCompany()
    {
        ViewUtils.PrintHeader("Удаление компании");
        var company = _repo.GetCompany(ConsoleInput.ReadInt("ID компании: "));
        if (company is null)
        {
            Pause("Компания не найдена.", isError: true);
            return;
        }

        if (!ConsoleInput.Confirm($"Удалить «{company.Name}» вместе с {company.Employees.Count} сотрудниками? y/n "))
        {
            Pause("Действие отменено.");
            return;
        }

        _repo.RemoveCompany(company);
        Pause("Компания и её сотрудники удалены.");
    }


    private void EmployeesMenu()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Управление сотрудниками");
            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Показать сотрудников");
            Console.WriteLine("3. Обновить сотрудника");
            Console.WriteLine("4. Удалить сотрудника");
            Console.WriteLine("5. Назад");

            switch (ConsoleInput.ReadInt("Выберите пункт: "))
            {
                case 1: AddEmployee(); break;
                case 2: ShowEmployees(); break;
                case 3: UpdateEmployee(); break;
                case 4: RemoveEmployee(); break;
                case 5: return;
                default: Pause("Нет такого пункта меню."); break;
            }
        }
    }

    private void AddEmployee()
    {
        ViewUtils.PrintHeader("Добавление сотрудника");
        var company = _repo.GetCompany(ConsoleInput.ReadInt("ID компании: "));
        if (company is null)
        {
            Pause("Компания не найдена.", isError: true);
            return;
        }

        var name = ConsoleInput.ReadString("Имя сотрудника: ");
        if (string.IsNullOrWhiteSpace(name))
        {
            Pause("Имя не может быть пустым.", isError: true);
            return;
        }

        var employee = _repo.AddEmployee(name, company.Id);
        if (employee is null)
            Pause("Не удалось добавить сотрудника.", isError: true);
        else
            Pause($"Сотрудник добавлен: [Emp.ID: {employee.Id}] {employee.Name} → [{company.Name}]");
    }

    private void ShowEmployees()
    {
        ViewUtils.PrintHeader("Список сотрудников");
        var company = _repo.GetCompany(ConsoleInput.ReadInt("ID компании: "));
        if (company is null)
        {
            Pause("Компания не найдена.", isError: true);
            return;
        }

        var employees = _repo.GetEmployees(company).ToList();
        ViewUtils.PrintCompanyInfo(company);
        if (employees.Count == 0)
        {
            Pause("В компании нет сотрудников.");
            return;
        }

        foreach (var employee in employees)
            ViewUtils.PrintEmployeeInfo(employee);
        Pause();
    }

    private void UpdateEmployee()
    {
        ViewUtils.PrintHeader("Обновление сотрудника");
        var company = _repo.GetCompany(ConsoleInput.ReadInt("ID компании: "));
        if (company is null)
        {
            Pause("Компания не найдена.", isError: true);
            return;
        }

        var employee = _repo.GetEmployee(ConsoleInput.ReadInt("ID сотрудника: "), company.Id);
        if (employee is null)
        {
            Pause("Сотрудник не найден.", isError: true);
            return;
        }

        var newName = ConsoleInput.ReadString($"Новое имя (было «{employee.Name}»): ");
        if (string.IsNullOrWhiteSpace(newName))
        {
            Pause("Имя не может быть пустым. Действие отменено.", isError: true);
            return;
        }

        var updated = _repo.UpdateEmployee(new Employee(newName, employee.Id, company), company);
        Pause(updated is null ? "Сотрудник не найден." : $"Сотрудник обновлён: {updated.Name}",
              isError: updated is null);
    }

    private void RemoveEmployee()
    {
        ViewUtils.PrintHeader("Удаление сотрудника");
        var company = _repo.GetCompany(ConsoleInput.ReadInt("ID компании: "));
        if (company is null)
        {
            Pause("Компания не найдена.", isError: true);
            return;
        }

        var employee = _repo.GetEmployee(ConsoleInput.ReadInt("ID сотрудника: "), company.Id);
        if (employee is null)
        {
            Pause("Сотрудник не найден.", isError: true);
            return;
        }

        if (!ConsoleInput.Confirm($"Удалить сотрудника «{employee.Name}»? y/n "))
        {
            Pause("Действие отменено.");
            return;
        }

        _repo.RemoveEmployee(employee, company);
        Pause("Сотрудник удалён.");
    }


    private void ShowAllData()
    {
        ViewUtils.PrintHeader("Просмотр данных");
        var companies = _repo.GetCompanies().ToList();
        Console.WriteLine($"Всего компаний: {companies.Count}");

        foreach (var company in companies)
        {
            ViewUtils.PrintCompanyInfo(company);
            foreach (var employee in _repo.GetEmployees(company))
                ViewUtils.PrintEmployeeInfo(employee);
        }
        Pause();
    }

    private void ClearAllData()
    {
        ViewUtils.PrintHeader("Очистка всех данных");
        if (!ConsoleInput.Confirm("Удалить ВСЕ данные? y/n "))
        {
            Pause("Действие отменено.");
            return;
        }

        foreach (var company in _repo.GetCompanies())
            _repo.RemoveCompany(company);

        _repo.Context.Companies.Clear();
        Pause("Все данные удалены.");
    }


    private static void Pause(string? message = null, bool isError = false)
    {
        if (message is not null)
        {
            if (isError) ViewUtils.PrintError(message);
            else ViewUtils.PrintMessage(message);
        }

        Console.Write("Нажмите Enter для продолжения...");
        if (Console.ReadLine() is null)
            throw new EndOfStreamException();
    }
}
