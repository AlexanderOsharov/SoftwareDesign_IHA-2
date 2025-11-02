using System.Threading.Tasks;

namespace HseBank.Application.Patterns.Command;

/// <summary>
/// Интерфейс команды для реализации паттерна Команда.
/// </summary>
public interface ICommand {
    /// <summary>
    /// Выполняет команду.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию выполнения
    /// команды.</returns>
    Task ExecuteAsync();

    /// <summary>
    /// Отменяет выполнение команды.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию отмены
    /// команды.</returns>
    Task UndoAsync();
}
