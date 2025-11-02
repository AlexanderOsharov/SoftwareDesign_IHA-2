using System;
using System.Collections.Generic;
using System.Linq;
using HseBank.Core.Entities;
using HseBank.Core.Enums;
using HseBank.ConsoleApp.Menu;

namespace HseBank.ConsoleApp.Menu;

public static class MenuRenderer
{
    public static void RenderMainMenu()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("HSE-BANK - УЧЕТ ФИНАНСОВ");

        ConsoleHelper.WriteLineWithColor("1. Управление счетами", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("2. Управление категориями", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("3. Управление операциями", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("4. Аналитика", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("5. Импорт/Экспорт данных", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("6. Выход", ConsoleColor.White);

        ConsoleHelper.ShowSeparator();
        ConsoleHelper.WriteWithColor("Выберите опцию: ", ConsoleColor.Cyan);
    }

    public static void RenderAccountMenu()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("УПРАВЛЕНИЕ СЧЕТАМИ");

        ConsoleHelper.WriteLineWithColor("1. Создать счет", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("2. Показать все счета", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("3. Изменить счет", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("4. Удалить счет", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("5. Назад в главное меню", ConsoleColor.White);

        ConsoleHelper.ShowSeparator();
        ConsoleHelper.WriteWithColor("Выберите опцию: ", ConsoleColor.Cyan);
    }

    public static void RenderCategoryMenu()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("УПРАВЛЕНИЕ КАТЕГОРИЯМИ");

        ConsoleHelper.WriteLineWithColor("1. Создать категорию", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("2. Показать все категории", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("3. Изменить категорию", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("4. Удалить категорию", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("5. Назад в главное меню", ConsoleColor.White);

        ConsoleHelper.ShowSeparator();
        ConsoleHelper.WriteWithColor("Выберите опцию: ", ConsoleColor.Cyan);
    }

    public static void RenderOperationMenu()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("УПРАВЛЕНИЕ ОПЕРАЦИЯМИ");

        ConsoleHelper.WriteLineWithColor("1. Создать операцию", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("2. Показать все операции", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("3. Удалить операцию", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("4. Перевод между счетами", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("5. Назад в главное меню", ConsoleColor.White);

        ConsoleHelper.ShowSeparator();
        ConsoleHelper.WriteWithColor("Выберите опцию: ", ConsoleColor.Cyan);
    }

    public static void RenderAnalyticsMenu()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("АНАЛИТИКА");

        ConsoleHelper.WriteLineWithColor("1. Разница доходов и расходов за период", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("2. Группировка доходов по категориям", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("3. Группировка расходов по категориям", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("4. Пересчет балансов", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("5. 📊 Расширенная аналитика с графиками", ConsoleColor.Cyan);
        ConsoleHelper.WriteLineWithColor("6. ❤️ Анализ финансового здоровья", ConsoleColor.Green);
        ConsoleHelper.WriteLineWithColor("7. 🔄 Обнаружение переводов между счетами",
                                         ConsoleColor.Yellow);
        ConsoleHelper.WriteLineWithColor("8. 🔮 Финансовый прогноз", ConsoleColor.Magenta);
        ConsoleHelper.WriteLineWithColor("9. Назад в главное меню", ConsoleColor.White);

        ConsoleHelper.ShowSeparator();
        ConsoleHelper.WriteWithColor("Выберите опцию: ", ConsoleColor.Cyan);
    }

    public static void RenderImportExportMenu()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("ИМПОРТ/ЭКСПОРТ ДАННЫХ");

        ConsoleHelper.WriteLineWithColor("1. Экспорт данных (JSON, CSV, YAML)", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("2. Импорт данных (JSON, CSV, YAML)", ConsoleColor.White);
        ConsoleHelper.WriteLineWithColor("3. Назад в главное меню", ConsoleColor.White);

        ConsoleHelper.ShowSeparator();
        ConsoleHelper.WriteWithColor("Выберите опцию: ", ConsoleColor.Cyan);
    }

    public static void RenderAccountList(IEnumerable<BankAccount> accounts)
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("СПИСОК СЧЕТОВ");

        if (!accounts.Any())
        {
            ConsoleHelper.ShowInfo("Нет счетов");
            return;
        }

        ConsoleHelper.WriteLineWithColor($"{"ID",-38} {"Имя",-20} {"Баланс",-10}", ConsoleColor.Yellow);
        ConsoleHelper.WriteLineWithColor(new string('-', 60), ConsoleColor.Gray);

        foreach (var account in accounts)
        {
            ConsoleHelper.WriteLineWithColor($"{account.Id,-38} {account.Name,-20} {account.Balance:C}",
                                             ConsoleColor.White);
        }
    }

    public static void RenderCategoryList(IEnumerable<Category> categories)
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("СПИСОК КАТЕГОРИЙ");

        if (!categories.Any())
        {
            ConsoleHelper.ShowInfo("Нет категорий");
            return;
        }

        ConsoleHelper.WriteLineWithColor($"{"ID",-38} {"Тип",-10} {"Имя",-20}", ConsoleColor.Yellow);
        ConsoleHelper.WriteLineWithColor(new string('-', 60), ConsoleColor.Gray);

        foreach (var category in categories)
        {
            var type = category.Type == CategoryType.Income ? "Доход" : "Расход";
            ConsoleHelper.WriteLineWithColor($"{category.Id,-38} {type,-10} {category.Name,-20}",
                                             ConsoleColor.White);
        }
    }

    public static void RenderOperationList(IEnumerable<Operation> operations)
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("СПИСОК ОПЕРАЦИЙ");

        if (!operations.Any())
        {
            ConsoleHelper.ShowInfo("Нет операций");
            return;
        }

        ConsoleHelper.WriteLineWithColor(
            $"{"ID",-38} {"Тип",-10} {"Сумма",-10} {"Дата",-12} {"Описание",-20}", ConsoleColor.Yellow);
        ConsoleHelper.WriteLineWithColor(new string('-', 80), ConsoleColor.Gray);

        foreach (var operation in operations)
        {
            var type = operation.Type == OperationType.Income ? "Доход" : "Расход";
            ConsoleHelper.WriteLineWithColor(
                $"{operation.Id,-38} {type,-10} {operation.Amount:C,-10} {operation.Date:dd.MM.yyyy,-12} {operation.Description ?? "-",-20}",
                ConsoleColor.White);
        }
    }

    public static void RenderAnalyticsResult(string title, object result)
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader(title);

        if (result is decimal decimalValue)
        {
            ConsoleHelper.WriteLineWithColor($"Результат: {decimalValue:C}", ConsoleColor.Green);
        }
        else if (result is Dictionary<string, decimal> dictionary)
        {
            if (!dictionary.Any())
            {
                ConsoleHelper.ShowInfo("Нет данных для отображения");
                return;
            }

            ConsoleHelper.WriteLineWithColor($"{"Категория",-20} {"Сумма",-15}", ConsoleColor.Yellow);
            ConsoleHelper.WriteLineWithColor(new string('-', 40), ConsoleColor.Gray);

            foreach (var item in dictionary)
            {
                ConsoleHelper.WriteLineWithColor($"{item.Key,-20} {item.Value:C,-15}", ConsoleColor.White);
            }
        }
        else if (result is Dictionary<Guid, decimal> guidDictionary)
        {
            ConsoleHelper.WriteLineWithColor($"{"Счет",-40} {"Баланс",-15}", ConsoleColor.Yellow);
            ConsoleHelper.WriteLineWithColor(new string('-', 60), ConsoleColor.Gray);

            foreach (var item in guidDictionary)
            {
                ConsoleHelper.WriteLineWithColor($"{item.Key,-40} {item.Value:C,-15}", ConsoleColor.White);
            }
        }

        ConsoleHelper.ShowSeparator();
    }
}
