using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;

namespace HseBank.Infrastructure.FileHandlers;

/// <summary>
/// Обработчик файлов для работы с CSV форматом.
/// </summary>
public class CsvFileHandler : IFileHandler
{
    /// <summary>
    /// Читает данные из CSV файла и десериализует их в указанный тип.
    /// </summary>
    /// <typeparam name="T">Тип для десериализации данных.</typeparam>
    /// <param name="filePath">Путь к файлу.</param>
    /// <returns>Десериализованные данные.</returns>
    public async Task<T> ReadAsync<T>(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Файл не найден: {filePath}");

        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(
            reader, new CsvConfiguration(CultureInfo.InvariantCulture) { HasHeaderRecord = true });

        var records = csv.GetRecords<T>();
        var firstRecord = records.FirstOrDefault();

        if (firstRecord == null)
            throw new InvalidOperationException("Файл не содержит данных");

        return await Task.FromResult(firstRecord);
    }

    /// <summary>
    /// Сериализует данные в CSV формат и записывает их в файл.
    /// </summary>
    /// <param name="filePath">Путь к файлу.</param>
    /// <param name="data">Данные для сериализации.</param>
    public async Task WriteAsync<T>(string filePath, T data)
    {
        using var writer = new StreamWriter(filePath);
        using var csv = new CsvWriter(
            writer, new CsvConfiguration(CultureInfo.InvariantCulture) { HasHeaderRecord = true });

        if (data is IEnumerable<object> records)
        {
            foreach (var record in records)
            {
                csv.WriteRecord(record);
                await csv.NextRecordAsync();
            }
        }
        else
        {
            csv.WriteRecord(data);
            await csv.NextRecordAsync();
        }

        await writer.FlushAsync();
    }
}
