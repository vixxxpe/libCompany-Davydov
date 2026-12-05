namespace CEConsole;

public static class ConsoleInput
{
    private static readonly string[] YesAnswers = { "y", "yes", "д", "да" };
    private static readonly string[] NoAnswers = { "n", "no", "н", "нет" };

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(ReadLineOrThrow()?.Trim(), out var result))
                return result;

            Console.WriteLine("Введите корректное число.");
        }
    }

    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim();
    }

    public static bool Confirm(string prompt = "Подтвердите действие: y/n ")
    {
        while (true)
        {
            Console.Write(prompt);
            var answer = ReadLineOrThrow()?.Trim().ToLowerInvariant();

            if (answer is not null && YesAnswers.Contains(answer))
                return true;
            if (answer is not null && NoAnswers.Contains(answer))
                return false;

            Console.WriteLine("Введите y/n (да/нет).");
        }
    }

    private static string? ReadLineOrThrow()
    {
        var line = Console.ReadLine();
        if (line is null)
            throw new EndOfStreamException();
        return line;
    }
}
