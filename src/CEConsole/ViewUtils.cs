using libCompEmp;

namespace CEConsole;

public static class ViewUtils
{
    private const string Line = "═══════════════════════════════════════";

    public static void PrintHeader(string title)
    {
        try { Console.Clear(); }
        catch (IOException) { }

        Console.WriteLine(Line);
        Console.WriteLine($" {title}");
        Console.WriteLine(Line);
    }

    public static void PrintCompanyInfo(Company company)
    {
        Console.WriteLine($"[ID: {company.Id}] {company.Name} (сотрудников: {company.Employees.Count})");
    }

    public static void PrintEmployeeInfo(Employee employee)
    {
        var companyName = employee.Company?.Name ?? "—";
        Console.WriteLine($"  [Emp.ID: {employee.Id}] {employee.Name} → Компания: [{companyName}] (ID компании: {employee.CompanyId})");
    }

    public static void PrintSeparator()
    {
        Console.WriteLine(new string('─', 39));
    }

    public static void PrintMessage(string message)
    {
        Console.WriteLine(message);
    }

    public static void PrintError(string message)
    {
        var previous = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ForegroundColor = previous;
    }
}
