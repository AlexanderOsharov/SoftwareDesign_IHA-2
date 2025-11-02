using System;

namespace HseBank.ConsoleApp.Menu;

public static class ConsoleHelper
{
    public static void WriteWithColor(string text, ConsoleColor color)
    {
        var originalColor = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ForegroundColor = originalColor;
    }

    public static void WriteLineWithColor(string text, ConsoleColor color)
    {
        var originalColor = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = originalColor;
    }

    public static void ClearScreen()
    {
        Console.Clear();
    }

    public static void ShowHeader(string title)
    {
        ConsoleHelper.WriteLineWithColor(new string('=', 60), ConsoleColor.Cyan);
        ConsoleHelper.WriteLineWithColor($" {title}", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor(new string('=', 60), ConsoleColor.Cyan);
        Console.WriteLine();
    }

    public static void ShowSuccess(string message)
    {
        ConsoleHelper.WriteLineWithColor($"✓ {message}", ConsoleColor.Green);
    }

    public static void ShowError(string message)
    {
        ConsoleHelper.WriteLineWithColor($"✗ {message}", ConsoleColor.Red);
    }

    public static void ShowInfo(string message)
    {
        ConsoleHelper.WriteLineWithColor($"ℹ {message}", ConsoleColor.Yellow);
    }

    public static void ShowSeparator()
    {
        Console.WriteLine(new string('-', 60));
    }

    public static void ShowPressAnyKeyToContinue()
    {
        ConsoleHelper.WriteLineWithColor("\nНажмите любую клавишу для продолжения...",
                                         ConsoleColor.Gray);
        Console.ReadKey();
    }

    public static string GetInput(string prompt, bool allowEmpty = false)
    {
        while (true)
        {
            ConsoleHelper.WriteWithColor($"{prompt}: ", ConsoleColor.Cyan);
            var input = Console.ReadLine()?.Trim();

            if (allowEmpty || !string.IsNullOrWhiteSpace(input))
                return input ?? string.Empty;

            ConsoleHelper.WriteLineWithColor("Пожалуйста, введите значение", ConsoleColor.Red);
        }
    }

    public static decimal GetDecimalInput(string prompt, bool allowZero = true,
                                          bool allowNegative = false)
    {
        while (true)
        {
            var input = GetInput(prompt);

            if (decimal.TryParse(input, out var result))
            {
                if (!allowNegative && result < 0)
                {
                    ConsoleHelper.WriteLineWithColor("Пожалуйста, введите неотрицательное число",
                                                     ConsoleColor.Red);
                    continue;
                }

                if (!allowZero && result == 0)
                {
                    ConsoleHelper.WriteLineWithColor("Пожалуйста, введите число отличное от нуля",
                                                     ConsoleColor.Red);
                    continue;
                }

                return result;
            }

            ConsoleHelper.WriteLineWithColor("Пожалуйста, введите корректное число", ConsoleColor.Red);
        }
    }

    public static DateTime GetDateInput(string prompt)
    {
        while (true)
        {
            var input = GetInput($"{prompt} (дд.мм.гггг)");
            if (DateTime.TryParse(input, out var result))
                return result;

            ConsoleHelper.WriteLineWithColor("Пожалуйста, введите корректную дату", ConsoleColor.Red);
        }
    }

    public static Guid GetGuidInput(string prompt)
    {
        while (true)
        {
            var input = GetInput(prompt);
            if (Guid.TryParse(input, out var result))
                return result;

            ConsoleHelper.WriteLineWithColor("Пожалуйста, введите корректный GUID", ConsoleColor.Red);
        }
    }

    public static bool GetConfirmation(string prompt)
    {
        while (true)
        {
            ConsoleHelper.WriteWithColor($"{prompt} (y/n): ", ConsoleColor.Yellow);
            var input = Console.ReadLine()?.Trim().ToLower();

            if (input == "y" || input == "yes" || input == "д" || input == "да")
                return true;
            if (input == "n" || input == "no" || input == "н" || input == "нет")
                return false;

            ConsoleHelper.WriteLineWithColor("Пожалуйста, введите 'y' для да или 'n' для нет",
                                             ConsoleColor.Red);
        }
    }
}
