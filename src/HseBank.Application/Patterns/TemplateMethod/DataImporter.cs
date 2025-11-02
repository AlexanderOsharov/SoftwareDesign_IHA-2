using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HseBank.Core.Entities;
using HseBank.Core.Enums;
using HseBank.Core.Interfaces;

namespace HseBank.Application.Patterns.TemplateMethod;

/// <summary>
/// Абстрактный базовый класс для импорта данных из файлов различных форматов.
/// Реализует паттерн Шаблонный метод для определения общего алгоритма импорта.
/// </summary>
public abstract class DataImporter
{
    protected readonly IAccountRepository _accountRepository;
    protected readonly ICategoryRepository _categoryRepository;
    protected readonly IOperationRepository _operationRepository;

    /// <summary>
    /// Создает новый экземпляр импортера данных.
    /// </summary>
    /// <param name="accountRepository">Репозиторий для работы со счетами.</param>
    /// <param name="categoryRepository">Репозиторий для работы с категориями.</param>
    /// <param name="operationRepository">Репозиторий для работы с операциями.</param>
    protected DataImporter(IAccountRepository accountRepository,
                           ICategoryRepository categoryRepository,
                           IOperationRepository operationRepository)
    {
        _accountRepository = accountRepository;
        _categoryRepository = categoryRepository;
        _operationRepository = operationRepository;
    }

    /// <summary>
    /// Основной метод импорта данных из файла.
    /// Шаблонный метод, определяющий общий алгоритм импорта.
    /// </summary>
    /// <param name="filePath">Путь к файлу для импорта.</param>
    /// <returns>Задача, представляющая асинхронную операцию импорта.</returns>
    public async Task ImportAsync(string filePath)
    {
        try
        {
            // Шаг 1: Чтение данных из файла (абстрактный метод)
            var importData = await ReadDataFromFileAsync(filePath);

            // Шаг 2: Валидация данных
            ValidateData(importData);

            // Шаг 3: Очистка существующих данных
            await ClearExistingDataAsync();

            // Шаг 4: Импорт счетов
            await ImportAccountsAsync(importData);

            // Шаг 5: Импорт категорий
            await ImportCategoriesAsync(importData);

            // Шаг 6: Импорт операций
            await ImportOperationsAsync(importData);

            // Шаг 7: Сохранение изменений
            await SaveChangesAsync();

            await OnImportCompletedAsync(importData);
        }
        catch (Exception ex)
        {
            await OnImportFailedAsync(ex);
            throw;
        }
    }

    /// <summary>
    /// Абстрактный метод для чтения данных из файла конкретного формата.
    /// </summary>
    /// <param name="filePath">Путь к файлу.</param>
    /// <returns>Данные для импорта.</returns>
    protected abstract Task<ImportData> ReadDataFromFileAsync(string filePath);

    /// <summary>
    /// Валидирует данные перед импортом.
    /// </summary>
    /// <param name="importData">Данные для импорта.</param>
    protected virtual void ValidateData(ImportData importData)
    {
        if (importData == null)
            throw new ArgumentNullException(nameof(importData), "Данные для импорта не могут быть null");

        if (importData.Accounts == null)
            throw new ArgumentException("Отсутствуют данные счетов");

        if (importData.Categories == null)
            throw new ArgumentException("Отсутствуют данные категорий");

        if (importData.Operations == null)
            throw new ArgumentException("Отсутствуют данные операций");
    }

    /// <summary>
    /// Очищает существующие данные.
    /// </summary>
    protected virtual async Task ClearExistingDataAsync()
    {
        var existingAccounts = await _accountRepository.GetAllAsync();
        foreach (var account in existingAccounts)
        {
            await _accountRepository.DeleteAsync(account.Id);
        }

        var existingCategories = await _categoryRepository.GetAllAsync();
        foreach (var category in existingCategories)
        {
            await _categoryRepository.DeleteAsync(category.Id);
        }

        var existingOperations = await _operationRepository.GetAllAsync();
        foreach (var operation in existingOperations)
        {
            await _operationRepository.DeleteAsync(operation.Id);
        }
    }

    /// <summary>
    /// Импортирует счета.
    /// </summary>
    /// <param name="importData">Данные для импорта.</param>
    protected virtual async Task ImportAccountsAsync(ImportData importData)
    {
        foreach (var accountData in importData.Accounts)
        {
            var account = BankAccount.Create(accountData.Name, accountData.Balance);
            // Сохраняем оригинальный ID если указан
            if (accountData.Id != Guid.Empty)
            {
                var idProperty = typeof(BankAccount).GetProperty("Id");
                idProperty?.SetValue(account, accountData.Id);
            }
            await _accountRepository.AddAsync(account);
        }
    }

    /// <summary>
    /// Импортирует категории.
    /// </summary>
    /// <param name="importData">Данные для импорта.</param>
    protected virtual async Task ImportCategoriesAsync(ImportData importData)
    {
        foreach (var categoryData in importData.Categories)
        {
            var category = Category.Create(categoryData.Type, categoryData.Name);
            // Сохраняем оригинальный ID если указан
            if (categoryData.Id != Guid.Empty)
            {
                var idProperty = typeof(Category).GetProperty("Id");
                idProperty?.SetValue(category, categoryData.Id);
            }
            await _categoryRepository.AddAsync(category);
        }
    }

    /// <summary>
    /// Импортирует операции.
    /// </summary>
    /// <param name="importData">Данные для импорта.</param>
    protected virtual async Task ImportOperationsAsync(ImportData importData)
    {
        foreach (var operationData in importData.Operations)
        {
            var operation =
                Operation.Create(operationData.Type, operationData.BankAccountId, operationData.Amount,
                                 operationData.Date, operationData.Description, operationData.CategoryId);

            // Сохраняем оригинальный ID если указан
            if (operationData.Id != Guid.Empty)
            {
                var idProperty = typeof(Operation).GetProperty("Id");
                idProperty?.SetValue(operation, operationData.Id);
            }

            await _operationRepository.AddAsync(operation);
        }
    }

    /// <summary>
    /// Сохраняет все изменения в репозиториях.
    /// </summary>
    protected virtual async Task SaveChangesAsync()
    {
        await _accountRepository.SaveChangesAsync();
        await _categoryRepository.SaveChangesAsync();
        await _operationRepository.SaveChangesAsync();
    }

    /// <summary>
    /// Вызывается после успешного завершения импорта.
    /// </summary>
    /// <param name="importData">Импортированные данные.</param>
    protected virtual Task OnImportCompletedAsync(ImportData importData)
    {
        return Task.CompletedTask;
    }

    /// <summary>
    /// Вызывается при ошибке импорта.
    /// </summary>
    /// <param name="exception">Исключение.</param>
    protected virtual Task OnImportFailedAsync(Exception exception)
    {
        return Task.CompletedTask;
    }
}

/// <summary>
/// Класс для хранения данных импорта.
/// </summary>
public class ImportData
{
    public List<AccountImportData> Accounts { get; set; } = new();
    public List<CategoryImportData> Categories { get; set; } = new();
    public List<OperationImportData> Operations { get; set; } = new();
}

/// <summary>
/// Данные счета для импорта.
/// </summary>
public class AccountImportData
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Balance { get; set; }
}

/// <summary>
/// Данные категории для импорта.
/// </summary>
public class CategoryImportData
{
    public Guid Id { get; set; }
    public CategoryType Type { get; set; }
    public string Name { get; set; } = string.Empty;
}

/// <summary>
/// Данные операции для импорта.
/// </summary>
public class OperationImportData
{
    public Guid Id { get; set; }
    public OperationType Type { get; set; }
    public Guid BankAccountId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string? Description { get; set; }
    public Guid? CategoryId { get; set; }
}
