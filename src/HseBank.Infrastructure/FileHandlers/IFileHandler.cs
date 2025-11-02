using System.Threading.Tasks;

namespace HseBank.Infrastructure.FileHandlers;

/// <summary>
/// Интерфейс обработчика файлов для чтения и записи данных в различных форматах.
/// </summary>
public interface IFileHandler
{
    /// <summary>
    /// Читает данные из файла и десериализует их в указанный тип.
    /// </summary>
    /// <typeparam name="T">Тип для десериализации данных.</typeparam>
    /// <param name="filePath">Путь к файлу.</param>
    /// <returns>Десериализованные данные.</returns>
    Task<T> ReadAsync<T>(string filePath);
    
    /// <summary>
    /// Сериализует данные и записывает их в файл.
    /// </summary>
    /// <param name="filePath">Путь к файлу.</param>
    /// <param name="data">Данные для сериализации.</param>
    Task WriteAsync<T>(string filePath, T data);
}