using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;
using HseBank.Core.Entities;
using HseBank.Core.Enums;
using HseBank.Core.Interfaces;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace HseBank.Application.Services;

/// <summary>
/// Сервис для импорта и экспорта данных в различные форматы файлов.
/// Поддерживает форматы JSON, CSV и YAML.
/// </summary>
public class FileImportExportService
{
    private readonly IAccountRepository _accountRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IOperationRepository _operationRepository;
    private readonly IAnalyticsService _analyticsService;

    /// <summary>
    /// Создает новый экземпляр сервиса импорта/экспорта данных.
    /// </summary>
    /// <param name="accountRepository">Репозиторий для работы с банковскими счетами.</param>
    /// <param name="categoryRepository">Репозиторий для работы с категориями.</param>
    /// <param name="operationRepository">Репозиторий для работы с финансовыми операциями.</param>
    /// <param name="analyticsService">Сервис аналитики для пересчета балансов.</param>
    public FileImportExportService(IAccountRepository accountRepository,
                                   ICategoryRepository categoryRepository,
                                   IOperationRepository operationRepository,
                                   IAnalyticsService analyticsService)
    {
        _accountRepository = accountRepository;
        _categoryRepository = categoryRepository;
        _operationRepository = operationRepository;
        _analyticsService = analyticsService;
    }

    /// <summary>
    /// Экспортирует все данные в файл указанного формата.
    /// </summary>
    /// <param name="filePath">Путь к файлу для экспорта.</param>
    /// <param name="format">Формат файла (json, csv, yaml).</param>
    /// <returns>Задача, представляющая асинхронную операцию экспорта данных.</returns>
    public async Task ExportAllDataAsync(string filePath, string format)
    {
        var accounts = (await _accountRepository.GetAllAsync()).ToList();
        var categories = (await _categoryRepository.GetAllAsync()).ToList();
        var operations = (await _operationRepository.GetAllAsync()).ToList();

        var exportData =
            new
            {
                Accounts = accounts.Select(a => new { a.Id, a.Name, a.InitialBalance, a.Balance }),
                Categories = categories,
                Operations = operations
            };

        switch (format.ToLower())
        {
            case "json":
                await ExportToJsonAsync(filePath, exportData);
                break;
            case "csv":
                await ExportToCsvAsync(filePath, accounts, categories, operations);
                break;
            case "yaml":
                await ExportToYamlAsync(filePath, exportData);
                break;
            default:
                throw new ArgumentException($"Неподдерживаемый формат: {format}");
        }
    }

    /// <summary>
    /// Импортирует данные из файла указанного формата.
    /// </summary>
    /// <param name="filePath">Путь к файлу для импорта.</param>
    /// <param name="format">Формат файла (json, csv, yaml).</param>
    /// <returns>Задача, представляющая асинхронную операцию импорта данных.</returns>
    public async Task ImportAllDataAsync(string filePath, string format)
    {
        switch (format.ToLower())
        {
            case "csv":
                await ImportFromCsvAsync(filePath);
                break;
            default:
                if (!File.Exists(filePath))
                    throw new FileNotFoundException($"Файл не найден: {filePath}");

                await ClearExistingDataAsync();

                if (format.ToLower() == "json")
                    await ImportFromJsonAsync(filePath);
                else if (format.ToLower() == "yaml")
                    await ImportFromYamlAsync(filePath);
                else
                    throw new ArgumentException($"Неподдерживаемый формат: {format}");
                break;
        }

        // После импорта пересчитываем балансы на основе начальных балансов и ВСЕХ операций
        await _analyticsService.RecalculateBalancesAsync();
    }

    private async Task ClearExistingDataAsync()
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

        await _accountRepository.SaveChangesAsync();
        await _categoryRepository.SaveChangesAsync();
        await _operationRepository.SaveChangesAsync();
    }

    private async Task ExportToJsonAsync(string filePath, object data)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var json = JsonSerializer.Serialize(data, options);
        await File.WriteAllTextAsync(filePath, json, Encoding.UTF8);
    }

    private async Task ExportToCsvAsync(string filePath, List<BankAccount> accounts,
                                        List<Category> categories, List<Operation> operations)
    {
        var baseName = Path.ChangeExtension(filePath, null);

        // Конфигурация CSV с кавычками для всех полей
        var config = new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            Delimiter = ",",
            ShouldQuote = args => true  // Все поля в кавычках
        };

        // Экспорт счетов (с начальным и текущим балансом)
        var accountsFile = baseName + "_accounts.csv";
        using (var writer = new StreamWriter(accountsFile, false, Encoding.UTF8)) using (
            var csv = new CsvWriter(writer, config))
        {
            await csv.WriteRecordsAsync(
                accounts.Select(a => new { a.Id, a.Name, a.InitialBalance, a.Balance }));
        }

        // Экспорт категорий
        var categoriesFile = baseName + "_categories.csv";
        using (var writer = new StreamWriter(categoriesFile, false, Encoding.UTF8)) using (
            var csv = new CsvWriter(writer, config))
        {
            await csv.WriteRecordsAsync(categories.Select(c => new { c.Id, c.Type, c.Name }));
        }

        // Экспорт операций
        var operationsFile = baseName + "_operations.csv";
        using (var writer = new StreamWriter(operationsFile, false, Encoding.UTF8)) using (
            var csv = new CsvWriter(writer, config))
        {
            await csv.WriteRecordsAsync(operations.Select(
                o => new {
                    o.Id,
                    o.Type,
                    o.BankAccountId,
                    o.Amount,
                    Date = o.Date.ToString("yyyy-MM-dd HH:mm:ss"),
                    o.Description,
                    o.CategoryId
                }));
        }
    }

    private async Task ExportToYamlAsync(string filePath, object data)
    {
        var serializer =
            new SerializerBuilder().WithNamingConvention(PascalCaseNamingConvention.Instance).Build();

        var yaml = serializer.Serialize(data);
        await File.WriteAllTextAsync(filePath, yaml, Encoding.UTF8);
    }

    private async Task ImportFromJsonAsync(string filePath)
    {
        var json = await File.ReadAllTextAsync(filePath);
        var importData = JsonSerializer.Deserialize<JsonImportData>(
            json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (importData?.Accounts != null)
        {
            foreach (var account in importData.Accounts)
            {
                // Создаем счет с начальным балансом из файла и сохранением ID
                var newAccount = BankAccount.CreateWithId(account.Id, account.Name, account.InitialBalance);
                await _accountRepository.AddAsync(newAccount);
            }
        }

        if (importData?.Categories != null)
        {
            foreach (var category in importData.Categories)
            {
                // Создаем категорию с сохранением ID
                var newCategory = Category.CreateWithId(category.Id, category.Type, category.Name);
                await _categoryRepository.AddAsync(newCategory);
            }
        }

        if (importData?.Operations != null)
        {
            foreach (var operation in importData.Operations)
            {
                // Создаем операцию с сохранением ID
                var newOperation = Operation.CreateWithId(
                    operation.Id, operation.Type, operation.BankAccountId, operation.Amount, operation.Date,
                    operation.Description, operation.CategoryId);

                await _operationRepository.AddAsync(newOperation);
            }
        }

        await _accountRepository.SaveChangesAsync();
        await _categoryRepository.SaveChangesAsync();
        await _operationRepository.SaveChangesAsync();
    }

    private async Task ImportFromCsvAsync(string baseName)
    {
        var directory = Directory.GetCurrentDirectory();
        var accountsFile = Path.Combine(directory, baseName + "_accounts.csv");
        var categoriesFile = Path.Combine(directory, baseName + "_categories.csv");
        var operationsFile = Path.Combine(directory, baseName + "_operations.csv");

        // Проверяем существование всех трех файлов
        var missingFiles = new List<string>();
        if (!File.Exists(accountsFile))
            missingFiles.Add(Path.GetFileName(accountsFile));
        if (!File.Exists(categoriesFile))
            missingFiles.Add(Path.GetFileName(categoriesFile));
        if (!File.Exists(operationsFile))
            missingFiles.Add(Path.GetFileName(operationsFile));

        if (missingFiles.Any())
        {
            throw new FileNotFoundException(
                $"Отсутствуют CSV файлы: {string.Join(", ", missingFiles)}. " +
                $"Убедитесь, что все три файла существуют в директории: {directory}");
        }

        // Очищаем существующие данные
        await ClearExistingDataAsync();

        // Конфигурация CSV для чтения с кавычками
        var config = new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            MissingFieldFound = null,
            BadDataFound = null,
            Delimiter = ","
        };

        // Импорт счетов - создаем с начальным балансом из файла и сохранением ID
        using (var reader = new StreamReader(accountsFile, Encoding.UTF8)) using (
            var csv = new CsvReader(reader, config))
        {
            var accounts = csv.GetRecords<CsvAccount>().ToList();
            foreach (var account in accounts)
            {
                try
                {
                    // Создаем счет с начальным балансом из файла и сохранением ID
                    var newAccount =
                        BankAccount.CreateWithId(account.Id, account.Name, account.InitialBalance);
                    await _accountRepository.AddAsync(newAccount);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Ошибка импорта счета: {ex.Message}");
                }
            }
        }

        // Импорт категорий с сохранением ID
        using (var reader = new StreamReader(categoriesFile, Encoding.UTF8)) using (
            var csv = new CsvReader(reader, config))
        {
            var categories = csv.GetRecords<CsvCategory>().ToList();
            foreach (var category in categories)
            {
                try
                {
                    var newCategory = Category.CreateWithId(category.Id, category.Type, category.Name);
                    await _categoryRepository.AddAsync(newCategory);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Ошибка импорта категории: {ex.Message}");
                }
            }
        }

        // Импорт операций с сохранением ID
        using (var reader = new StreamReader(operationsFile, Encoding.UTF8)) using (
            var csv = new CsvReader(reader, config))
        {
            csv.Context.RegisterClassMap<CsvOperationMap>();

            var operations = csv.GetRecords<CsvOperation>().ToList();
            foreach (var operation in operations)
            {
                try
                {
                    var newOperation = Operation.CreateWithId(
                        operation.Id, operation.Type, operation.BankAccountId, operation.Amount,
                        operation.Date, operation.Description, operation.CategoryId);

                    await _operationRepository.AddAsync(newOperation);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Ошибка импорта операции: {ex.Message}");
                }
            }
        }

        await _accountRepository.SaveChangesAsync();
        await _categoryRepository.SaveChangesAsync();
        await _operationRepository.SaveChangesAsync();
    }

    private async Task ImportFromYamlAsync(string filePath)
    {
        var yaml = await File.ReadAllTextAsync(filePath);
        var deserializer = new DeserializerBuilder()
                               .WithNamingConvention(PascalCaseNamingConvention.Instance)
                               .IgnoreUnmatchedProperties()
                               .Build();

        try
        {
            var importData = deserializer.Deserialize<YamlImportData>(yaml);

            if (importData?.Accounts != null)
            {
                foreach (var account in importData.Accounts)
                {
                    try
                    {
                        // Создаем счет с начальным балансом из файла и сохранением ID
                        var newAccount =
                            BankAccount.CreateWithId(account.Id, account.Name, account.InitialBalance);
                        await _accountRepository.AddAsync(newAccount);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Ошибка импорта счета: {ex.Message}");
                    }
                }
            }

            if (importData?.Categories != null)
            {
                foreach (var category in importData.Categories)
                {
                    try
                    {
                        var newCategory = Category.CreateWithId(category.Id, category.Type, category.Name);
                        await _categoryRepository.AddAsync(newCategory);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Ошибка импорта категории: {ex.Message}");
                    }
                }
            }

            if (importData?.Operations != null)
            {
                foreach (var operation in importData.Operations)
                {
                    try
                    {
                        var newOperation = Operation.CreateWithId(
                            operation.Id, operation.Type, operation.BankAccountId, operation.Amount,
                            operation.Date, operation.Description, operation.CategoryId);

                        await _operationRepository.AddAsync(newOperation);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Ошибка импорта операции: {ex.Message}");
                    }
                }
            }

            await _accountRepository.SaveChangesAsync();
            await _categoryRepository.SaveChangesAsync();
            await _operationRepository.SaveChangesAsync();
        }
        catch (YamlDotNet.Core.YamlException ex)
        {
            throw new InvalidOperationException($"Ошибка парсинга YAML файла: {ex.Message}");
        }
    }
}

// Классы для десериализации JSON (camelCase)
public class JsonImportData
{
    public List<JsonAccount> Accounts { get; set; } = new();
    public List<JsonCategory> Categories { get; set; } = new();
    public List<JsonOperation> Operations { get; set; } = new();
}

public class JsonAccount
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal InitialBalance { get; set; }
    public decimal Balance { get; set; }
}

public class JsonCategory
{
    public Guid Id { get; set; }
    public CategoryType Type { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class JsonOperation
{
    public Guid Id { get; set; }
    public OperationType Type { get; set; }
    public Guid BankAccountId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string? Description { get; set; }
    public Guid? CategoryId { get; set; }
}

// Классы для десериализации YAML (PascalCase)
public class YamlImportData
{
    public List<YamlAccount> Accounts { get; set; } = new();
    public List<YamlCategory> Categories { get; set; } = new();
    public List<YamlOperation> Operations { get; set; } = new();
}

public class YamlAccount
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal InitialBalance { get; set; }
    public decimal Balance { get; set; }
}

public class YamlCategory
{
    public Guid Id { get; set; }
    public CategoryType Type { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class YamlOperation
{
    public Guid Id { get; set; }
    public OperationType Type { get; set; }
    public Guid BankAccountId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string? Description { get; set; }
    public Guid? CategoryId { get; set; }
}

// Классы для десериализации CSV
public class CsvAccount
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal InitialBalance { get; set; }
    public decimal Balance { get; set; }
}

public class CsvCategory
{
    public Guid Id { get; set; }
    public CategoryType Type { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class CsvOperation
{
    public Guid Id { get; set; }
    public OperationType Type { get; set; }
    public Guid BankAccountId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string? Description { get; set; }
    public Guid? CategoryId { get; set; }
}

// Маппинг для CSV операций
public sealed class CsvOperationMap : ClassMap<CsvOperation>
{
    public CsvOperationMap()
    {
        Map(m => m.Id).Name("Id");
        Map(m => m.Type).Name("Type");
        Map(m => m.BankAccountId).Name("BankAccountId");
        Map(m => m.Amount).Name("Amount");
        Map(m => m.Date).Name("Date");
        Map(m => m.Description).Name("Description");
        Map(m => m.CategoryId).Name("CategoryId").Optional();
    }
}
