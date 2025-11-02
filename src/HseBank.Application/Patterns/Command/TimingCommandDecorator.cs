using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace HseBank.Application.Patterns.Command;

/// <summary>
/// Декоратор команды для измерения времени выполнения.
/// Реализует паттерн Декоратор для добавления функциональности измерения
/// времени без изменения исходного кода команд.
/// </summary>
public class TimingCommandDecorator : ICommand {
    /// <summary>
    /// Декорируемая команда.
    /// </summary>
    private readonly ICommand _command;

    /// <summary>
    /// Действие для логирования результатов измерения времени.
    /// </summary>
    private readonly Action<string, TimeSpan>? _logAction;

    /// <summary>
    /// Создает новый экземпляр декоратора для измерения времени выполнения
    /// команды.
    /// </summary>
    /// <param name="command">Команда, время выполнения которой нужно
    /// измерить.</param> <param name="logAction">Действие для логирования
    /// результатов (опционально).</param>
    public TimingCommandDecorator(ICommand command,
                                  Action<string, TimeSpan>? logAction = null) {
        _command = command ?? throw new ArgumentNullException(nameof(command));
        _logAction = logAction;
    }

    /// <summary>
    /// Выполняет декорированную команду с измерением времени выполнения.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию выполнения
    /// команды.</returns>
    public async Task ExecuteAsync() {
        var stopwatch = Stopwatch.StartNew();
        try {
            await _command.ExecuteAsync();
        } finally {
            stopwatch.Stop();
            _logAction?.Invoke(_command.GetType().Name, stopwatch.Elapsed);
        }
    }

    /// <summary>
    /// Отменяет выполнение декорированной команды с измерением времени.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию отмены
    /// команды.</returns>
    public async Task UndoAsync() {
        var stopwatch = Stopwatch.StartNew();
        try {
            await _command.UndoAsync();
        } finally {
            stopwatch.Stop();
            _logAction?.Invoke($"{_command.GetType().Name}.Undo",
                               stopwatch.Elapsed);
        }
    }
}
