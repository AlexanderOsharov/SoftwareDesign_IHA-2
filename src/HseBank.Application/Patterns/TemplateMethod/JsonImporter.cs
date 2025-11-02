using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using HseBank.Core.Interfaces;

namespace HseBank.Application.Patterns.TemplateMethod;

/// <summary>
/// Импортер данных из JSON формата.
/// </summary>
public class JsonImporter : DataImporter
{
    /// <summary>
    /// Создает новый экземпляр JSON импортера.
    /// </summary>
    /// <param name="accountRepository">Репозиторий для работы со счетами.</param>
    /// <param name="categoryRepository">Репозиторий для работы с категориями.</param>
    /// <param name="operationRepository">Репозиторий для работы с операциями.</param>
    public JsonImporter(IAccountRepository accountRepository, ICategoryRepository categoryRepository,
                        IOperationRepository operationRepository)
        : base(accountRepository, categoryRepository, operationRepository) { }

    /// <summary>
    /// Читает данные из JSON файла.
    /// </summary>
    /// <param name="filePath">Путь к JSON файлу.</param>
    /// <returns>Данные для импорта.</returns>
    protected override async Task<ImportData> ReadDataFromFileAsync(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"JSON файл не найден: {filePath}");

        try
        {
            var json = await File.ReadAllTextAsync(filePath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var importData = JsonSerializer.Deserialize<ImportData>(json, options);
            if (importData == null)
                throw new InvalidOperationException("Не удалось десериализовать JSON файл");

            return importData;
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException($"Ошибка парсинга JSON: {ex.Message}", ex);
        }
    }
}
