using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using HseBank.Application.Patterns.Facade;
using HseBank.Application.Services;
using HseBank.ConsoleApp.Menu;
using HseBank.Core.Entities;
using HseBank.Core.Enums;
using HseBank.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace HseBank.ConsoleApp.Menu;

public class MenuSystem
{
    private readonly FinanceFacade _financeFacade;
    private readonly IServiceProvider _serviceProvider;
    private bool _isRunning = true;

    public MenuSystem(FinanceFacade financeFacade, IServiceProvider serviceProvider)
    {
        _financeFacade = financeFacade;
        _serviceProvider = serviceProvider;
    }

    public async Task RunAsync()
    {
        await InitializeSampleDataAsync();

        while (_isRunning)
        {
            MenuRenderer.RenderMainMenu();
            var option = Console.ReadLine();

            switch (option?.Trim())
            {
                case MenuOptions.ACCOUNT_MANAGEMENT:
                    await HandleAccountMenuAsync();
                    break;
                case MenuOptions.CATEGORY_MANAGEMENT:
                    await HandleCategoryMenuAsync();
                    break;
                case MenuOptions.OPERATION_MANAGEMENT:
                    await HandleOperationMenuAsync();
                    break;
                case MenuOptions.ANALYTICS:
                    await HandleAnalyticsMenuAsync();
                    break;
                case MenuOptions.IMPORT_EXPORT:
                    await HandleImportExportMenuAsync();
                    break;
                case MenuOptions.EXIT:
                    _isRunning = false;
                    ConsoleHelper.WriteLineWithColor("\nСпасибо за использование HSE-Bank!",
                                                     ConsoleColor.Green);
                    break;
                default:
                    ConsoleHelper.ShowError("Неверный выбор. Попробуйте еще раз.");
                    ConsoleHelper.ShowPressAnyKeyToContinue();
                    break;
            }
        }
    }

    private async Task InitializeSampleDataAsync()
    {
        try
        {
            // Create sample accounts
            await _financeFacade.CreateAccountAsync("Основной счет", 10000);
            await _financeFacade.CreateAccountAsync("Сберегательный счет", 50000);

            // Create sample categories
            await _financeFacade.CreateCategoryAsync(CategoryType.Income, "Зарплата");
            await _financeFacade.CreateCategoryAsync(CategoryType.Income, "Кэшбэк");
            await _financeFacade.CreateCategoryAsync(CategoryType.Expense, "Продукты");
            await _financeFacade.CreateCategoryAsync(CategoryType.Expense, "Кафе");
            await _financeFacade.CreateCategoryAsync(CategoryType.Expense, "Транспорт");
            await _financeFacade.CreateCategoryAsync(CategoryType.Expense,
                                                     "Переводы");  // Новая категория для переводов

            // Create sample operations
            var accounts = (await _financeFacade.GetAllAccountsAsync()).ToList();
            var categories = (await _financeFacade.GetAllCategoriesAsync()).ToList();

            var salaryCategory =
                categories.FirstOrDefault(c => c.Name == "Зарплата" && c.Type == CategoryType.Income);
            var productsCategory =
                categories.FirstOrDefault(c => c.Name == "Продукты" && c.Type == CategoryType.Expense);
            var cafeCategory =
                categories.FirstOrDefault(c => c.Name == "Кафе" && c.Type == CategoryType.Expense);

            if (accounts.Any() && salaryCategory != null && productsCategory != null &&
                cafeCategory != null)
            {
                await _financeFacade.CreateOperationAsync(OperationType.Income, accounts[0].Id, 85000,
                                                          DateTime.Now.AddMonths(-1),
                                                          "Ежемесячная зарплата", salaryCategory.Id);

                await _financeFacade.CreateOperationAsync(OperationType.Expense, accounts[0].Id, 12000,
                                                          DateTime.Now.AddDays(-15), "Покупка продуктов",
                                                          productsCategory.Id);

                await _financeFacade.CreateOperationAsync(OperationType.Expense, accounts[0].Id, 3500,
                                                          DateTime.Now.AddDays(-5), "Обед в кафе",
                                                          cafeCategory.Id);

                // Создаем пример перевода между счетами
                if (accounts.Count >= 2)
                {
                    await _financeFacade.TransferBetweenAccountsAsync(accounts[0].Id, accounts[1].Id, 5000,
                                                                      DateTime.Now.AddDays(-2),
                                                                      "Перевод на сбережения");
                }
            }
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при инициализации данных: {ex.Message}");
        }
    }

    private async Task HandleAccountMenuAsync()
    {
        while (true)
        {
            MenuRenderer.RenderAccountMenu();
            var option = Console.ReadLine();

            switch (option?.Trim())
            {
                case MenuOptions.CREATE_ACCOUNT:
                    await CreateAccountAsync();
                    break;
                case MenuOptions.LIST_ACCOUNTS:
                    await ListAccountsAsync();
                    break;
                case MenuOptions.UPDATE_ACCOUNT:
                    await UpdateAccountAsync();
                    break;
                case MenuOptions.DELETE_ACCOUNT:
                    await DeleteAccountAsync();
                    break;
                case MenuOptions.BACK_TO_MAIN:
                    return;
                default:
                    ConsoleHelper.ShowError("Неверный выбор. Попробуйте еще раз.");
                    ConsoleHelper.ShowPressAnyKeyToContinue();
                    break;
            }
        }
    }

    private async Task CreateAccountAsync()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("СОЗДАНИЕ СЧЕТА");

        try
        {
            var name = ConsoleHelper.GetInput("Введите название счета");
            var initialBalance = ConsoleHelper.GetDecimalInput(
                "Введите начальный баланс (0 для пропуска)", allowZero: true, allowNegative: false);

            var account = await _financeFacade.CreateAccountAsync(name, initialBalance);
            ConsoleHelper.ShowSuccess($"Счет '{account.Name}' успешно создан с ID: {account.Id}");
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при создании счета: {ex.Message}");
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task ListAccountsAsync()
    {
        try
        {
            var accounts = await _financeFacade.GetAllAccountsAsync();
            MenuRenderer.RenderAccountList(accounts);
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при получении счетов: {ex.Message}");
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task UpdateAccountAsync()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("ИЗМЕНЕНИЕ СЧЕТА");

        try
        {
            var accounts = await _financeFacade.GetAllAccountsAsync();
            if (!accounts.Any())
            {
                ConsoleHelper.ShowInfo("Нет счетов для изменения");
                ConsoleHelper.ShowPressAnyKeyToContinue();
                return;
            }

            MenuRenderer.RenderAccountList(accounts);
            ConsoleHelper.ShowSeparator();

            var accountId = ConsoleHelper.GetGuidInput("Введите ID счета для изменения");
            var account = await _financeFacade.GetAccountByIdAsync(accountId);

            if (account == null)
            {
                ConsoleHelper.ShowError("Счет не найден");
                ConsoleHelper.ShowPressAnyKeyToContinue();
                return;
            }

            var newName = ConsoleHelper.GetInput($"Введите новое название (текущее: {account.Name})");
            await _financeFacade.UpdateAccountAsync(accountId, newName);

            ConsoleHelper.ShowSuccess($"Счет успешно обновлен");
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при изменении счета: {ex.Message}");
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task DeleteAccountAsync()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("УДАЛЕНИЕ СЧЕТА");

        try
        {
            var accounts = await _financeFacade.GetAllAccountsAsync();
            if (!accounts.Any())
            {
                ConsoleHelper.ShowInfo("Нет счетов для удаления");
                ConsoleHelper.ShowPressAnyKeyToContinue();
                return;
            }

            MenuRenderer.RenderAccountList(accounts);
            ConsoleHelper.ShowSeparator();

            var accountId = ConsoleHelper.GetGuidInput("Введите ID счета для удаления");
            var account = await _financeFacade.GetAccountByIdAsync(accountId);

            if (account == null)
            {
                ConsoleHelper.ShowError("Счет не найден");
                ConsoleHelper.ShowPressAnyKeyToContinue();
                return;
            }

            ConsoleHelper.WriteWithColor($"Вы уверены, что хотите удалить счет '{account.Name}'? (y/n): ",
                                         ConsoleColor.Red);

            var confirm = Console.ReadLine()?.Trim().ToLower();
            if (confirm == "y")
            {
                await _financeFacade.DeleteAccountAsync(accountId);
                ConsoleHelper.ShowSuccess($"Счет успешно удален");
            }
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при удалении счета: {ex.Message}");
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task HandleCategoryMenuAsync()
    {
        while (true)
        {
            MenuRenderer.RenderCategoryMenu();
            var option = Console.ReadLine();

            switch (option?.Trim())
            {
                case MenuOptions.CREATE_CATEGORY:
                    await CreateCategoryAsync();
                    break;
                case MenuOptions.LIST_CATEGORIES:
                    await ListCategoriesAsync();
                    break;
                case MenuOptions.UPDATE_CATEGORY:
                    await UpdateCategoryAsync();
                    break;
                case MenuOptions.DELETE_CATEGORY:
                    await DeleteCategoryAsync();
                    break;
                case MenuOptions.BACK_TO_MAIN_FROM_CATEGORY:
                    return;
                default:
                    ConsoleHelper.ShowError("Неверный выбор. Попробуйте еще раз.");
                    ConsoleHelper.ShowPressAnyKeyToContinue();
                    break;
            }
        }
    }

    private async Task CreateCategoryAsync()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("СОЗДАНИЕ КАТЕГОРИИ");

        try
        {
            ConsoleHelper.WriteLineWithColor("Выберите тип категории:", ConsoleColor.White);
            ConsoleHelper.WriteLineWithColor("1. Доход", ConsoleColor.White);
            ConsoleHelper.WriteLineWithColor("2. Расход", ConsoleColor.White);
            ConsoleHelper.WriteWithColor("Ваш выбор: ", ConsoleColor.Cyan);

            var typeOption = Console.ReadLine()?.Trim();
            CategoryType categoryType;

            if (typeOption == "1")
                categoryType = CategoryType.Income;
            else if (typeOption == "2")
                categoryType = CategoryType.Expense;
            else if (!string.IsNullOrWhiteSpace(typeOption) &&
                     Enum.TryParse<CategoryType>(typeOption, true, out var parsed))
                categoryType = parsed;
            else
                categoryType = CategoryType.Expense;

            var name = ConsoleHelper.GetInput("Введите название категории");
            var category = await _financeFacade.CreateCategoryAsync(categoryType, name);

            ConsoleHelper.ShowSuccess(
                $"Категория '{category.Name}' ({categoryType}) успешно создана с ID: {category.Id}");
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при создании категории: {ex.Message}");
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task ListCategoriesAsync()
    {
        try
        {
            var categories = await _financeFacade.GetAllCategoriesAsync();
            MenuRenderer.RenderCategoryList(categories);
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при получении категорий: {ex.Message}");
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task UpdateCategoryAsync()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("ИЗМЕНЕНИЕ КАТЕГОРИИ");

        try
        {
            var categories = await _financeFacade.GetAllCategoriesAsync();
            if (!categories.Any())
            {
                ConsoleHelper.ShowInfo("Нет категорий для изменения");
                ConsoleHelper.ShowPressAnyKeyToContinue();
                return;
            }

            MenuRenderer.RenderCategoryList(categories);
            ConsoleHelper.ShowSeparator();

            var categoryId = ConsoleHelper.GetGuidInput("Введите ID категории для изменения");
            var category = await _financeFacade.GetCategoryByIdAsync(categoryId);

            if (category == null)
            {
                ConsoleHelper.ShowError("Категория не найден");
                ConsoleHelper.ShowPressAnyKeyToContinue();
                return;
            }

            ConsoleHelper.WriteLineWithColor($"Текущий тип: {category.Type}", ConsoleColor.White);
            ConsoleHelper.WriteLineWithColor("1. Доход", ConsoleColor.White);
            ConsoleHelper.WriteLineWithColor("2. Расход", ConsoleColor.White);
            ConsoleHelper.WriteWithColor("Новый тип (оставьте пустым для сохранения текущего): ",
                                         ConsoleColor.Cyan);

            var newTypeInput = Console.ReadLine()?.Trim();
            CategoryType newType = category.Type;

            if (!string.IsNullOrWhiteSpace(newTypeInput))
            {
                newType = newTypeInput == "1" ? CategoryType.Income : CategoryType.Expense;
            }

            var newName = ConsoleHelper.GetInput($"Введите новое название (текущее: {category.Name})");
            await _financeFacade.UpdateCategoryAsync(categoryId, newType, newName);

            ConsoleHelper.ShowSuccess($"Категория успешно обновлена");
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при изменении категории: {ex.Message}");
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task DeleteCategoryAsync()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("УДАЛЕНИЕ КАТЕГОРИИ");

        try
        {
            var categories = await _financeFacade.GetAllCategoriesAsync();
            if (!categories.Any())
            {
                ConsoleHelper.ShowInfo("Нет категорий для удаления");
                ConsoleHelper.ShowPressAnyKeyToContinue();
                return;
            }

            MenuRenderer.RenderCategoryList(categories);
            ConsoleHelper.ShowSeparator();

            var categoryId = ConsoleHelper.GetGuidInput("Введите ID категории для удаления");
            var category = await _financeFacade.GetCategoryByIdAsync(categoryId);

            if (category == null)
            {
                ConsoleHelper.ShowError("Категория не найдена");
                ConsoleHelper.ShowPressAnyKeyToContinue();
                return;
            }

            ConsoleHelper.WriteWithColor(
                $"Вы уверены, что хотите удалить категорию '{category.Name}'? (y/n): ", ConsoleColor.Red);

            var confirm = Console.ReadLine()?.Trim().ToLower();
            if (confirm == "y")
            {
                await _financeFacade.DeleteCategoryAsync(categoryId);
                ConsoleHelper.ShowSuccess($"Категория успешно удалена");
            }
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при удалении категории: {ex.Message}");
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task HandleOperationMenuAsync()
    {
        while (true)
        {
            MenuRenderer.RenderOperationMenu();
            var option = Console.ReadLine();

            switch (option?.Trim())
            {
                case MenuOptions.CREATE_OPERATION:
                    await CreateOperationAsync();
                    break;
                case MenuOptions.LIST_OPERATIONS:
                    await ListOperationsAsync();
                    break;
                case MenuOptions.DELETE_OPERATION:
                    await DeleteOperationAsync();
                    break;
                case MenuOptions.TRANSFER_BETWEEN_ACCOUNTS:  // Новый пункт - перевод между счетами
                    await TransferBetweenAccountsAsync();
                    break;
                case MenuOptions.BACK_TO_MAIN_FROM_OPERATION:
                    return;
                default:
                    ConsoleHelper.ShowError("Неверный выбор. Попробуйте еще раз.");
                    ConsoleHelper.ShowPressAnyKeyToContinue();
                    break;
            }
        }
    }

    private async Task CreateOperationAsync()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("СОЗДАНИЕ ОПЕРАЦИИ");

        try
        {
            var accounts = await _financeFacade.GetAllAccountsAsync();
            var categories = await _financeFacade.GetAllCategoriesAsync();

            if (!accounts.Any())
            {
                ConsoleHelper.ShowError("Нет счетов. Создайте счет сначала.");
                ConsoleHelper.ShowPressAnyKeyToContinue();
                return;
            }

            // Выбор счета
            MenuRenderer.RenderAccountList(accounts);
            ConsoleHelper.ShowSeparator();

            var accountId = ConsoleHelper.GetGuidInput("Введите ID счета");
            var account = await _financeFacade.GetAccountByIdAsync(accountId);

            if (account == null)
            {
                ConsoleHelper.ShowError("Счет не найден");
                ConsoleHelper.ShowPressAnyKeyToContinue();
                return;
            }

            // Выбор типа операции
            ConsoleHelper.WriteLineWithColor("\nВыберите тип операции:", ConsoleColor.White);
            ConsoleHelper.WriteLineWithColor("1. Доход", ConsoleColor.White);
            ConsoleHelper.WriteLineWithColor("2. Расход", ConsoleColor.White);
            ConsoleHelper.WriteWithColor("Ваш выбор: ", ConsoleColor.Cyan);

            var typeOption = Console.ReadLine()?.Trim();
            var operationType = typeOption == "1" ? OperationType.Income : OperationType.Expense;

            // Ввод суммы
            var amount = ConsoleHelper.GetDecimalInput("Введите сумму операции", allowZero: false,
                                                       allowNegative: false);

            var date = ConsoleHelper.GetDateInput("Введите дату операции");
            var description = ConsoleHelper.GetInput("Введите описание (опционально)", true);

            // Выбор категории (опционально)
            Guid? categoryId = null;

            if (categories.Any())
            {
                var relevantCategories = categories
                                             .Where(c => c.Type == (operationType == OperationType.Income
                                                                        ? CategoryType.Income
                                                                        : CategoryType.Expense))
                                             .ToList();

                if (relevantCategories.Any())
                {
                    MenuRenderer.RenderCategoryList(relevantCategories);
                    ConsoleHelper.ShowSeparator();

                    var categoryInput = ConsoleHelper.GetInput(
                        "Введите ID категории (или оставьте пустым для пропуска)", true);

                    if (!string.IsNullOrWhiteSpace(categoryInput) &&
                        Guid.TryParse(categoryInput, out var catId))
                    {
                        if (relevantCategories.Any(c => c.Id == catId))
                            categoryId = catId;
                        else
                            ConsoleHelper.ShowInfo("Выбранная категория не соответствует типу операции");
                    }
                }
            }

            // Создание операции
            var operation = await _financeFacade.CreateOperationAsync(operationType, accountId, amount,
                                                                      date, description, categoryId);

            ConsoleHelper.ShowSuccess($"Операция успешно создана с ID: {operation.Id}");
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при создании операции: {ex.Message}");
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task TransferBetweenAccountsAsync()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("🔄 ПЕРЕВОД МЕЖДУ СЧЕТАМИ");

        try
        {
            var accounts = await _financeFacade.GetAllAccountsAsync();
            if (accounts.Count() < 2)
            {
                ConsoleHelper.ShowError("Необходимо как минимум 2 счета для перевода");
                ConsoleHelper.ShowPressAnyKeyToContinue();
                return;
            }

            MenuRenderer.RenderAccountList(accounts);
            ConsoleHelper.ShowSeparator();

            var fromAccountId = ConsoleHelper.GetGuidInput("Введите ID счета для списания");
            var toAccountId = ConsoleHelper.GetGuidInput("Введите ID счета для зачисления");

            if (fromAccountId == toAccountId)
            {
                ConsoleHelper.ShowError("Нельзя переводить средства на тот же счет");
                ConsoleHelper.ShowPressAnyKeyToContinue();
                return;
            }

            var amount = ConsoleHelper.GetDecimalInput("Введите сумму перевода", allowZero: false,
                                                       allowNegative: false);
            var date = ConsoleHelper.GetDateInput("Введите дату перевода");
            var description = ConsoleHelper.GetInput("Введите описание перевода (опционально)", true);

            await _financeFacade.TransferBetweenAccountsAsync(fromAccountId, toAccountId, amount, date,
                                                              description);
            ConsoleHelper.ShowSuccess("Перевод успешно выполнен!");
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при выполнении перевода: {ex.Message}");
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task ListOperationsAsync()
    {
        try
        {
            var operations = await _financeFacade.GetAllOperationsAsync();
            MenuRenderer.RenderOperationList(operations);
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при получении операций: {ex.Message}");
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task DeleteOperationAsync()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("УДАЛЕНИЕ ОПЕРАЦИИ");

        try
        {
            var operations = await _financeFacade.GetAllOperationsAsync();
            if (!operations.Any())
            {
                ConsoleHelper.ShowInfo("Нет операций для удаления");
                ConsoleHelper.ShowPressAnyKeyToContinue();
                return;
            }

            MenuRenderer.RenderOperationList(operations);
            ConsoleHelper.ShowSeparator();

            var operationId = ConsoleHelper.GetGuidInput("Введите ID операции для удаления");
            var operation = await _financeFacade.GetOperationByIdAsync(operationId);

            if (operation == null)
            {
                ConsoleHelper.ShowError("Операция не найдена");
                ConsoleHelper.ShowPressAnyKeyToContinue();
                return;
            }

            ConsoleHelper.WriteWithColor(
                $"Вы уверены, что хотите удалить операцию '{operation.Description ?? operation.Type.ToString()}'? (y/n): ",
                ConsoleColor.Red);

            var confirm = Console.ReadLine()?.Trim().ToLower();
            if (confirm == "y")
            {
                await _financeFacade.DeleteOperationAsync(operationId);
                ConsoleHelper.ShowSuccess($"Операция успешно удалена");
            }
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при удалении операции: {ex.Message}");
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task HandleAnalyticsMenuAsync()
    {
        while (true)
        {
            MenuRenderer.RenderAnalyticsMenu();
            var option = Console.ReadLine();

            switch (option?.Trim())
            {
                case MenuOptions.BALANCE_DIFFERENCE:
                    await GetBalanceDifferenceAsync();
                    break;
                case MenuOptions.INCOME_BY_CATEGORY:
                    await GetIncomeByCategoryAsync();
                    break;
                case MenuOptions.EXPENSES_BY_CATEGORY:
                    await GetExpensesByCategoryAsync();
                    break;
                case MenuOptions.RECALCULATE_BALANCES:
                    await RecalculateBalancesAsync();
                    break;
                case MenuOptions.ADVANCED_ANALYTICS:
                    await ShowAdvancedAnalyticsAsync();
                    break;
                case MenuOptions.FINANCIAL_HEALTH:
                    await ShowFinancialHealthAsync();
                    break;
                case MenuOptions.DETECT_TRANSFERS:
                    await DetectTransfersAsync();
                    break;
                case MenuOptions.FINANCIAL_FORECAST:
                    await ShowFinancialForecastAsync();
                    break;
                case MenuOptions.BACK_TO_MAIN_FROM_ANALYTICS:
                    return;
                default:
                    ConsoleHelper.ShowError("Неверный выбор. Попробуйте еще раз.");
                    ConsoleHelper.ShowPressAnyKeyToContinue();
                    break;
            }
        }
    }

    private async Task GetBalanceDifferenceAsync()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("РАЗНИЦА ДОХОДОВ И РАСХОДОВ");

        try
        {
            var startDate = ConsoleHelper.GetDateInput("Введите начальную дату");
            var endDate = ConsoleHelper.GetDateInput("Введите конечную дату");

            var accounts = (await _financeFacade.GetAllAccountsAsync()).ToList();
            ConsoleHelper.WriteLineWithColor("Выберите счёт для анализа или нажмите Enter для всех:",
                                             ConsoleColor.White);
            MenuRenderer.RenderAccountList(accounts);

            ConsoleHelper.WriteWithColor("Введите ID счета или Enter для всех: ", ConsoleColor.Cyan);
            Guid? accountId = null;

            var accInput = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(accInput))
            {
                if (Guid.TryParse(accInput, out var aId))
                    accountId = aId;
                else
                {
                    ConsoleHelper.ShowError("Некорректный ID счета. Анализ будет выполнен по всем счетам.");
                }
            }

            var difference =
                await _financeFacade.GetBalanceDifferenceForPeriodAsync(startDate, endDate, accountId);
            MenuRenderer.RenderAnalyticsResult(
                $"РАЗНИЦА ЗА ПЕРИОД {startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy}", difference);
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при расчете разницы: {ex.Message}");
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task GetIncomeByCategoryAsync()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("ДОХОДЫ ПО КАТЕГОРИЯМ");

        try
        {
            var startDate = ConsoleHelper.GetDateInput("Введите начальную дату");
            var endDate = ConsoleHelper.GetDateInput("Введите конечную дату");

            var accounts = (await _financeFacade.GetAllAccountsAsync()).ToList();
            ConsoleHelper.WriteLineWithColor("Выберите счёт для анализа или нажмите Enter для всех:",
                                             ConsoleColor.White);
            MenuRenderer.RenderAccountList(accounts);

            ConsoleHelper.WriteWithColor("Введите ID счета или Enter для всех: ", ConsoleColor.Cyan);
            Guid? accountId = null;

            var accInput = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(accInput))
            {
                if (Guid.TryParse(accInput, out var aId))
                    accountId = aId;
                else
                    ConsoleHelper.ShowError("Некорректный ID счета. Анализ будет выполнен по всем счетам.");
            }

            var result = await _financeFacade.GetIncomeByCategoryAsync(startDate, endDate, accountId);
            MenuRenderer.RenderAnalyticsResult(
                $"ДОХОДЫ ПО КАТЕГОРИЯМ ЗА ПЕРИОД {startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy}", result);
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при группировке: {ex.Message}");
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task GetExpensesByCategoryAsync()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("РАСХОДЫ ПО КАТЕГОРИЯМ");

        try
        {
            var startDate = ConsoleHelper.GetDateInput("Введите начальную дату");
            var endDate = ConsoleHelper.GetDateInput("Введите конечную дату");

            var accounts = (await _financeFacade.GetAllAccountsAsync()).ToList();
            ConsoleHelper.WriteLineWithColor("Выберите счёт для анализа или нажмите Enter для всех:",
                                             ConsoleColor.White);
            MenuRenderer.RenderAccountList(accounts);

            ConsoleHelper.WriteWithColor("Введите ID счета или Enter для всех: ", ConsoleColor.Cyan);
            Guid? accountId = null;

            var accInput = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(accInput))
            {
                if (Guid.TryParse(accInput, out var aId))
                    accountId = aId;
                else
                    ConsoleHelper.ShowError("Некорректный ID счета. Анализ будет выполнен по всем счетам.");
            }

            var result = await _financeFacade.GetExpensesByCategoryAsync(startDate, endDate, accountId);
            MenuRenderer.RenderAnalyticsResult(
                $"РАСХОДЫ ПО КАТЕГОРИЯМ ЗА ПЕРИОД {startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy}", result);
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при группировке: {ex.Message}");
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task RecalculateBalancesAsync()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("ПЕРЕСЧЕТ БАЛАНСОВ");

        try
        {
            ConsoleHelper.WriteWithColor(
                "Вы уверены, что хотите пересчитать все балансы? Это может занять время. (y/n): ",
                ConsoleColor.Yellow);

            var confirm = Console.ReadLine()?.Trim().ToLower();
            if (confirm == "y")
            {
                await _financeFacade.RecalculateBalancesAsync();
                ConsoleHelper.ShowSuccess("Балансы успешно пересчитаны!");
            }
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при пересчете балансов: {ex.Message}");
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task ShowAdvancedAnalyticsAsync()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("📊 РАСШИРЕННАЯ АНАЛИТИКА");

        try
        {
            var startDate = ConsoleHelper.GetDateInput("Введите начальную дату");
            var endDate = ConsoleHelper.GetDateInput("Введите конечную дату");

            var accounts = (await _financeFacade.GetAllAccountsAsync()).ToList();
            ConsoleHelper.WriteLineWithColor("Выберите счет для анализа или нажмите Enter для всех:",
                                             ConsoleColor.White);
            MenuRenderer.RenderAccountList(accounts);

            ConsoleHelper.WriteWithColor("Введите ID счета или Enter для всех: ", ConsoleColor.Cyan);
            Guid? accountId = null;

            var accInput = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(accInput))
            {
                if (Guid.TryParse(accInput, out var aId))
                    accountId = aId;
            }

            // Получаем расширенный анализ
            var categoryAnalysis =
                await _financeFacade.GetCategoryAnalysisAsync(startDate, endDate, accountId);
            AnalyticsRenderer.RenderCategoryAnalysis(categoryAnalysis);

            // Создаем ASCII график
            var analyticsService =
                new AdvancedAnalyticsService(_serviceProvider.GetRequiredService<IAccountRepository>(),
                                             _serviceProvider.GetRequiredService<IOperationRepository>(),
                                             _serviceProvider.GetRequiredService<ICategoryRepository>());

            var topCategories = categoryAnalysis.CategoryStatistics.Take(8).ToDictionary(
                c => c.CategoryName, c => c.TotalAmount);

            var chart = analyticsService.CreateAsciiBarChart(topCategories, 50);
            ConsoleHelper.ShowSeparator();
            ConsoleHelper.WriteLineWithColor("📊 ВИЗУАЛИЗАЦИЯ ДАННЫХ:", ConsoleColor.Cyan);
            Console.WriteLine(chart);

        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при расширенной аналитике: {ex.Message}");
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task ShowFinancialHealthAsync()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("❤️ ФИНАНСОВОЕ ЗДОРОВЬЕ");

        try
        {
            var accounts = (await _financeFacade.GetAllAccountsAsync()).ToList();
            ConsoleHelper.WriteLineWithColor("Выберите счет для анализа или нажмите Enter для всех:",
                                             ConsoleColor.White);
            MenuRenderer.RenderAccountList(accounts);

            ConsoleHelper.WriteWithColor("Введите ID счета или Enter для всех: ", ConsoleColor.Cyan);
            Guid? accountId = null;

            var accInput = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(accInput))
            {
                if (Guid.TryParse(accInput, out var aId))
                    accountId = aId;
            }

            var healthReport = await _financeFacade.GetFinancialHealthReportAsync(accountId);
            AnalyticsRenderer.RenderFinancialHealthReport(healthReport);
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при анализе финансового здоровья: {ex.Message}");
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task DetectTransfersAsync()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("🔄 ОБНАРУЖЕНИЕ ПЕРЕВОДОВ");

        try
        {
            var startDate = ConsoleHelper.GetDateInput("Введите начальную дату");
            var endDate = ConsoleHelper.GetDateInput("Введите конечную дату");

            var transfers = await _financeFacade.DetectTransfersAsync(startDate, endDate);
            AnalyticsRenderer.RenderDetectedTransfers(transfers);
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при обнаружении переводов: {ex.Message}");
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task ShowFinancialForecastAsync()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("🔮 ФИНАНСОВЫЙ ПРОГНОЗ");

        try
        {
            var months = ConsoleHelper.GetDecimalInput("Введите количество месяцев для прогноза (1-12)",
                                                       allowZero: false, allowNegative: false);

            var forecast = await _financeFacade.GetFinancialForecastAsync((int)months);
            AnalyticsRenderer.RenderFinancialForecast(forecast);
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при создании прогноза: {ex.Message}");
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task HandleImportExportMenuAsync()
    {
        while (true)
        {
            MenuRenderer.RenderImportExportMenu();
            var option = Console.ReadLine();

            switch (option?.Trim())
            {
                case MenuOptions.EXPORT_DATA:
                    await ExportDataAsync();
                    break;
                case MenuOptions.IMPORT_DATA:
                    await ImportDataAsync();
                    break;
                case MenuOptions.BACK_TO_MAIN_FROM_IMPORT_EXPORT:
                    return;
                default:
                    ConsoleHelper.ShowError("Неверный выбор. Попробуйте еще раз.");
                    ConsoleHelper.ShowPressAnyKeyToContinue();
                    break;
            }
        }
    }

    private async Task ExportDataAsync()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("ЭКСПОРТ ДАННЫХ");

        try
        {
            ConsoleHelper.WriteLineWithColor("Выберите формат экспорта:", ConsoleColor.White);
            ConsoleHelper.WriteLineWithColor("1. JSON", ConsoleColor.White);
            ConsoleHelper.WriteLineWithColor("2. CSV", ConsoleColor.White);
            ConsoleHelper.WriteLineWithColor("3. YAML", ConsoleColor.White);
            ConsoleHelper.WriteWithColor("Ваш выбор: ", ConsoleColor.Cyan);

            var formatOption = Console.ReadLine()?.Trim();
            string format = formatOption switch
            {
                "1" => "json",
                "2" => "csv",
                "3" => "yaml",
                _ => "json"
            };

            string fileName;
            string outputMessage;

            if (format == "csv")
            {
                fileName = ConsoleHelper.GetInput($"Введите базовое имя файлов (например, data)");
                outputMessage =
                    $"Данные успешно экспортированы в файлы: {fileName}_accounts.csv, {fileName}_categories.csv, {fileName}_operations.csv";
            }
            else
            {
                fileName = ConsoleHelper.GetInput($"Введите имя файла (например, data.{format})");
                outputMessage = $"Данные успешно экспортированы в файл: {fileName}";
            }

            var outputPath = Path.Combine(Directory.GetCurrentDirectory(), fileName);

            // Используем FileImportExportService для экспорта
            var importService = _serviceProvider.GetRequiredService<FileImportExportService>();
            await importService.ExportAllDataAsync(outputPath, format);

            ConsoleHelper.ShowSuccess(outputMessage);
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при экспорте данных: {ex.Message}");
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task ImportDataAsync()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("ИМПОРТ ДАННЫХ");

        try
        {
            ConsoleHelper.WriteLineWithColor("Выберите формат импорта:", ConsoleColor.White);
            ConsoleHelper.WriteLineWithColor("1. JSON", ConsoleColor.White);
            ConsoleHelper.WriteLineWithColor("2. CSV", ConsoleColor.White);
            ConsoleHelper.WriteLineWithColor("3. YAML", ConsoleColor.White);
            ConsoleHelper.WriteWithColor("Ваш выбор: ", ConsoleColor.Cyan);

            var formatOption = Console.ReadLine()?.Trim();
            string format = formatOption switch
            {
                "1" => "json",
                "2" => "csv",
                "3" => "yaml",
                _ => "json"
            };

            string inputPath;
            string instructions = "";

            if (format == "csv")
            {
                instructions =
                    "Для CSV формата укажите БАЗОВОЕ имя файлов (без суффикса и расширения).\n" +
                    "Пример: если ваши файлы называются 'myfile_accounts.csv', 'myfile_categories.csv', 'myfile_operations.csv'\n" +
                    "то введите 'myfile'\n" +
                    "Файлы должны находиться в директории: " + Directory.GetCurrentDirectory();

                ConsoleHelper.ShowInfo(instructions);
                inputPath = ConsoleHelper.GetInput("Введите базовое имя файлов");
            }
            else
            {
                var fileName = ConsoleHelper.GetInput($"Введите имя файла (например, data.{format})");
                inputPath = Path.Combine(Directory.GetCurrentDirectory(), fileName);
            }

            // Используем FileImportExportService для импорта
            var importService = _serviceProvider.GetRequiredService<FileImportExportService>();
            await importService.ImportAllDataAsync(inputPath, format);

            ConsoleHelper.ShowSuccess($"Данные успешно импортированы!");

            // Показываем импортированные данные
            if (format == "csv")
            {
                await ShowImportedDataAsync();
            }
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при импорте данных: {ex.Message}");
            // Дополнительная информация для отладки
            if (ex.InnerException != null)
            {
                ConsoleHelper.ShowError($"Внутренняя ошибка: {ex.InnerException.Message}");
            }
        }

        ConsoleHelper.ShowPressAnyKeyToContinue();
    }

    private async Task ShowImportedDataAsync()
    {
        try
        {
            var accounts = await _financeFacade.GetAllAccountsAsync();
            var categories = await _financeFacade.GetAllCategoriesAsync();
            var operations = await _financeFacade.GetAllOperationsAsync();

            ConsoleHelper.ShowInfo(
                $"Импортировано: {accounts.Count()} счетов, {categories.Count()} категорий, {operations.Count()} операций");
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Ошибка при отображении импортированных данных: {ex.Message}");
        }
    }
}
