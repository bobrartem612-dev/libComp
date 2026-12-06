namespace CEConsole;

public static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        int result;
        while (!int.TryParse(Console.ReadLine(), out result))
        {
            Console.WriteLine("Введите целое число.");
            Console.Write(prompt);
        }
        return result;
    }

    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine();
    }

    public static bool Confirm(string prompt = "Подтвердите удаление: y/n")
    {
        Console.Write($"{prompt} ");
        string? input = Console.ReadLine()?.Trim().ToLower();

        return input == "y" || input == "yes" || input == "да" || input == "д";
    }
}