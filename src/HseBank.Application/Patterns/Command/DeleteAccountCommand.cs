using System;
using System.Linq;
using System.Threading.Tasks;
using HseBank.Core.Interfaces;

namespace HseBank.Application.Patterns.Command;

/// <summary>
/// Команда для удаления банковского счета.
/// Реализует паттерн Команда для инкапсуляции операции удаления счета.
/// </summary>
public class DeleteAccountCommand : ICommand {
    private readonly IAccountRepository _accountRepository;
    private readonly IOperationRepository _operationRepository;
    private readonly Guid _accountId;

    private Core.Entities.BankAccount? _deletedAccount;
    private System.Collections.Generic
        .List<Core.Entities.Operation>? _relatedOperations;

    /// <summary>
    /// Создает новую команду для удаления счета.
    /// </summary>
    /// <param name="accountRepository">Репозиторий для работы со
    /// счетами.</param> <param name="operationRepository">Репозиторий для
    /// работы с операциями.</param> <param name="accountId">Идентификатор
    /// удаляемого счета.</param>
    public DeleteAccountCommand(IAccountRepository accountRepository,
                                IOperationRepository operationRepository,
                                Guid accountId) {
        _accountRepository = accountRepository;
        _operationRepository = operationRepository;
        _accountId = accountId;
    }

    /// <summary>
    /// Выполняет команду удаления счета.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию удаления
    /// счета.</returns>
    public async Task ExecuteAsync() {
        // Проверяем существование счета
        var account = await _accountRepository.GetByIdAsync(_accountId);
        if (account == null)
            throw new ArgumentException($"Счет с ID {_accountId} не найден");

        // Сохраняем данные для возможной отмены
        _deletedAccount = account;

        // Проверяем, есть ли связанные операции
        var accountOperations =
            await _operationRepository.GetByAccountAsync(_accountId);
        _relatedOperations = accountOperations.ToList();

        if (_relatedOperations.Any())
            throw new InvalidOperationException(
                "Невозможно удалить счет, так как с ним связаны финансовые операции");

        // Удаляем счет
        await _accountRepository.DeleteAsync(_accountId);
        await _accountRepository.SaveChangesAsync();
    }

    /// <summary>
    /// Отменяет удаление счета.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию отмены удаления
    /// счета.</returns>
    public async Task UndoAsync() {
        if (_deletedAccount != null) {
            // Восстанавливаем счет
            await _accountRepository.AddAsync(_deletedAccount);
            await _accountRepository.SaveChangesAsync();
        }
    }
}
