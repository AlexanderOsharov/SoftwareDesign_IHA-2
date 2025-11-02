using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HseBank.Application.Patterns.Command;

/// <summary>
/// Инвокер команд для управления выполнением команд.
/// Реализует паттерн Команда для инкапсуляции запросов как объектов.
/// </summary>
public class CommandInvoker {
    /// <summary>
    /// Стек истории выполненных команд для возможности отмены.
    /// </summary>
    private readonly Stack<ICommand> _commandHistory = new();

    /// <summary>
    /// Словарь зарегистрированных команд по их именам.
    /// </summary>
    private readonly Dictionary<string, ICommand> _commands = new();

    /// <summary>
    /// Регистрирует новую команду с указанным именем.
    /// </summary>
    /// <param name="name">Имя команды для регистрации.</param>
    /// <param name="command">Команда для регистрации.</param>
    /// <exception cref="ArgumentException">Выбрасывается если команда с таким
    /// именем уже зарегистрирована.</exception>
    public void RegisterCommand(string name, ICommand command) {
        if (_commands.ContainsKey(name))
            throw new ArgumentException(
                $"Команда с именем '{name}' уже зарегистрирована");

        _commands[name] = command;
    }

    /// <summary>
    /// Выполняет команду по указанному имени.
    /// </summary>
    /// <param name="name">Имя команды для выполнения.</param>
    /// <returns>Задача, представляющая асинхронную операцию выполнения
    /// команды.</returns> <exception cref="ArgumentException">Выбрасывается
    /// если команда с указанным именем не найдена.</exception>
    public async Task ExecuteCommandAsync(string name) {
        if (!_commands.TryGetValue(name, out var command))
            throw new ArgumentException($"Команда '{name}' не найдена");

        await command.ExecuteAsync();
        _commandHistory.Push(command);
    }

    /// <summary>
    /// Отменяет последнюю выполненную команду.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию отмены
    /// команды.</returns>
    public async Task UndoLastCommandAsync() {
        if (_commandHistory.Count > 0) {
            var lastCommand = _commandHistory.Pop();
            await lastCommand.UndoAsync();
        }
    }

    /// <summary>
    /// Получает историю выполненных команд.
    /// </summary>
    /// <returns>Коллекция выполненных команд.</returns>
    public IEnumerable<ICommand> GetCommandHistory() {
        return _commandHistory.ToArray();
    }

    /// <summary>
    /// Очищает историю команд.
    /// </summary>
    public void ClearHistory() {
        _commandHistory.Clear();
    }
}
