using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;
using HseBank.Core.Entities;
using HseBank.Core.Enums;
using HseBank.Core.Interfaces;

namespace HseBank.Application.Patterns.TemplateMethod;

/// <summary>
/// Импортер данных из CSV формата.
/// </summary>
public class CsvImporter : DataImporter
{
    /// <summary>
    /// Создает новый экземпляр CSV импортера.
    /// </summary>
    /// <param name="accountRepository">Репозиторий для работы со счетами.</param>
    /// <param name="categoryRepository">Репозиторий для работы с категориями.</param>
    /// <param name="operationRepository">Репозиторий для работы с операциями.</param>
    public CsvImporter(IAccountRepository accountRepository, ICategoryRepository categoryRepository,
                       IOperationRepository operationRepository)
        : base(accountRepository, categoryRepository, operationRepository) { }

    /// <summary>
    /// Читает данные из CSV файлов.
    /// </summary>
    /// <param name="filePath">Базовый путь к файлам (без расширения).</param>
    /// <returns>Данные для импорта.</returns>
    protected override async Task<ImportData> ReadDataFromFileAsync(string filePath)
    {
        var basePath = Path.ChangeExtension(filePath, null);
        var accountsFile = basePath + "_accounts.csv";
        var categoriesFile = basePath + "_categories.csv";
        var operationsFile = basePath + "_operations.csv";

        if (!File.Exists(accountsFile) || !File.Exists(categoriesFile) || !File.Exists(operationsFile))
            throw new FileNotFoundException(
                $"CSV файлы не найдены. Ожидаются: {accountsFile}, {categoriesFile}, {operationsFile}");

        var importData = new ImportData();

        // Читаем счета
        importData.Accounts = await ReadCsvFileAsync<AccountImportData>(accountsFile);

        // Читаем категории
        importData.Categories = await ReadCsvFileAsync<CategoryImportData>(categoriesFile);

        // Читаем операции
        importData.Operations = await ReadCsvFileAsync<OperationImportData>(operationsFile);

        return importData;
    }

    private async Task<List<T>> ReadCsvFileAsync<T>(string filePath)
    {
        return await Task.Run(() => {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                Delimiter = ","
            };

            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, config);

            // Регистрируем маппинги в зависимости от типа
            if (typeof(T) == typeof(AccountImportData))
                csv.Context.RegisterClassMap<AccountImportMap>();
            else if (typeof(T) == typeof(CategoryImportData))
                csv.Context.RegisterClassMap<CategoryImportMap>();
            else if (typeof(T) == typeof(OperationImportData))
                csv.Context.RegisterClassMap<OperationImportMap>();

            var records = csv.GetRecords<T>();
            return records.ToList();
        });
    }
}

// Маппинги для CSV
public sealed class AccountImportMap : ClassMap<AccountImportData>
{
    public AccountImportMap()
    {
        Map(m => m.Id).Name("Id");
        Map(m => m.Name).Name("Name");
        Map(m => m.Balance).Name("Balance");
    }
}

public sealed class CategoryImportMap : ClassMap<CategoryImportData>
{
    public CategoryImportMap()
    {
        Map(m => m.Id).Name("Id");
        Map(m => m.Type)
            .Name("Type")
            .Convert(args => Enum.Parse<CategoryType>(args.Row.GetField("Type")));
        Map(m => m.Name).Name("Name");
    }
}

public sealed class OperationImportMap : ClassMap<OperationImportData>
{
    public OperationImportMap()
    {
        Map(m => m.Id).Name("Id");
        Map(m => m.Type)
            .Name("Type")
            .Convert(args => Enum.Parse<OperationType>(args.Row.GetField("Type")));
        Map(m => m.BankAccountId).Name("BankAccountId");
        Map(m => m.Amount).Name("Amount");
        Map(m => m.Date).Name("Date");
        Map(m => m.Description).Name("Description").Optional();
        Map(m => m.CategoryId).Name("CategoryId").Optional().Convert(args =>
            string.IsNullOrEmpty(args.Row.GetField("CategoryId")) ? null :
            (Guid?)Guid.Parse(args.Row.GetField("CategoryId")));
    }
}
