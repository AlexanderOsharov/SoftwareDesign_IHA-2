using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace HseBank.Infrastructure.FileHandlers;

/// <summary>
/// Обработчик файлов для работы с JSON форматом.
/// </summary>
public class JsonFileHandler : IFileHandler
{
    /// <summary>
    /// Читает данные из JSON файла и десериализует их в указанный тип.
    /// </summary>
    /// <typeparam name="T">Тип для десериализации данных.</typeparam>
    /// <param name="filePath">Путь к файлу.</param>
    /// <returns>Десериализованные данные.</returns>
    public async Task<T> ReadAsync<T>(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Файл не найден: {filePath}");

        var json = await File.ReadAllTextAsync(filePath);
        return JsonSerializer.Deserialize<T>(json) ??
               throw new JsonException("Ошибка десериализации JSON");
    }

    /// <summary>
    /// Сериализует данные в JSON формат и записывает их в файл.
    /// </summary>
    /// <param name="filePath">Путь к файлу.</param>
    /// <param name="data">Данные для сериализации.</param>
    public async Task WriteAsync<T>(string filePath, T data)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var json = JsonSerializer.Serialize(data, options);
        await File.WriteAllTextAsync(filePath, json);
    }
}
