using System;
using System.IO;
using System.Threading.Tasks;
using HseBank.Core.Interfaces;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace HseBank.Application.Patterns.TemplateMethod;

/// <summary>
/// Импортер данных из YAML формата.
/// </summary>
public class YamlImporter : DataImporter
{
    /// <summary>
    /// Создает новый экземпляр YAML импортера.
    /// </summary>
    /// <param name="accountRepository">Репозиторий для работы со счетами.</param>
    /// <param name="categoryRepository">Репозиторий для работы с категориями.</param>
    /// <param name="operationRepository">Репозиторий для работы с операциями.</param>
    public YamlImporter(IAccountRepository accountRepository, ICategoryRepository categoryRepository,
                        IOperationRepository operationRepository)
        : base(accountRepository, categoryRepository, operationRepository) { }

    /// <summary>
    /// Читает данные из YAML файла.
    /// </summary>
    /// <param name="filePath">Путь к YAML файлу.</param>
    /// <returns>Данные для импорта.</returns>
    protected override async Task<ImportData> ReadDataFromFileAsync(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"YAML файл не найден: {filePath}");

        try
        {
            var yaml = await File.ReadAllTextAsync(filePath);

            var deserializer = new DeserializerBuilder()
                                   .WithNamingConvention(CamelCaseNamingConvention.Instance)
                                   .IgnoreUnmatchedProperties()
                                   .Build();

            var importData = deserializer.Deserialize<ImportData>(yaml);
            if (importData == null)
                throw new InvalidOperationException("Не удалось десериализовать YAML файл");

            return importData;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Ошибка парсинга YAML: {ex.Message}", ex);
        }
    }
}
