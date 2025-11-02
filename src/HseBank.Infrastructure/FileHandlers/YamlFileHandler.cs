using System;
using System.IO;
using System.Threading.Tasks;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace HseBank.Infrastructure.FileHandlers;

/// <summary>
/// Обработчик файлов для работы с YAML форматом.
/// </summary>
public class YamlFileHandler : IFileHandler
{
    /// <summary>
    /// Читает данные из YAML файла и десериализует их в указанный тип.
    /// </summary>
    /// <typeparam name="T">Тип для десериализации данных.</typeparam>
    /// <param name="filePath">Путь к файлу.</param>
    /// <returns>Десериализованные данные.</returns>
    public async Task<T> ReadAsync<T>(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Файл не найден: {filePath}");

        var yaml = await File.ReadAllTextAsync(filePath);
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build();
        
        return deserializer.Deserialize<T>(yaml);
    }

    /// <summary>
    /// Сериализует данные в YAML формат и записывает их в файл.
    /// </summary>
    /// <param name="filePath">Путь к файлу.</param>
    /// <param name="data">Данные для сериализации.</param>
    public async Task WriteAsync<T>(string filePath, T data)
    {
        var serializer = new SerializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .WithIndentedSequences()
            .Build();
        
        var yaml = serializer.Serialize(data);
        await File.WriteAllTextAsync(filePath, yaml);
    }
}