using System;
using System.Threading.Tasks;
using HseBank.Core.Interfaces;

namespace HseBank.Application.Patterns.Command;

/// <summary>
/// Команда для удаления финансовой операции.
/// Реализует паттерн Команда для инкапсуляции операции удаления финансовой
/// операции.
/// </summary>
public class DeleteOperationCommand : ICommand {
    private readonly IOperationRepository _operationRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly Guid _operationId;

    private Core.Entities.Operation? _deletedOperation;
    private Core.Entities.BankAccount? _affectedAccount;

    /// <summary>
    /// Создает новую команду для удаления операции.
    /// </summary>
    /// <param name="operationRepository">Репозиторий для работы с
    /// операциями.</param> <param name="accountRepository">Репозиторий для
    /// работы со счетами.</param> <param name="operationId">Идентификатор
    /// удаляемой операции.</param>
    public DeleteOperationCommand(IOperationRepository operationRepository,
                                  IAccountRepository accountRepository,
                                  Guid operationId) {
        _operationRepository = operationRepository;
        _accountRepository = accountRepository;
        _operationId = operationId;
    }

    /// <summary>
    /// Выполняет команду удаления операции.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию удаления
    /// операции.</returns>
    public async Task ExecuteAsync() {
        // Получаем операцию
        var operation = await _operationRepository.GetByIdAsync(_operationId);
        if (operation == null)
            throw new ArgumentException(
                $"Операция с ID {_operationId} не найдена");

        // Сохраняем данные для возможной отмены
        _deletedOperation = operation;

        // Получаем связанный счет
        var account =
            await _accountRepository.GetByIdAsync(operation.BankAccountId);
        if (account == null)
            throw new ArgumentException(
                $"Счет с ID {operation.BankAccountId} не найден");

        _affectedAccount = account;

        // Корректируем баланс счета
        if (operation.Type == Core.Enums.OperationType.Income)
            account.SubtractFromBalance(operation.Amount);
        else
            account.AddToBalance(operation.Amount);

        // Сохраняем изменения
        await _accountRepository.UpdateAsync(account);
        await _operationRepository.DeleteAsync(_operationId);

        await _accountRepository.SaveChangesAsync();
        await _operationRepository.SaveChangesAsync();
    }

    /// <summary>
    /// Отменяет удаление операции.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию отмены удаления
    /// операции.</returns>
    public async Task UndoAsync() {
        if (_deletedOperation != null && _affectedAccount != null) {
            // Восстанавливаем исходный баланс счета
            if (_deletedOperation.Type == Core.Enums.OperationType.Income)
                _affectedAccount.AddToBalance(_deletedOperation.Amount);
            else
                _affectedAccount.SubtractFromBalance(_deletedOperation.Amount);

            // Восстанавливаем операцию
            await _operationRepository.AddAsync(_deletedOperation);
            await _accountRepository.UpdateAsync(_affectedAccount);

            await _accountRepository.SaveChangesAsync();
            await _operationRepository.SaveChangesAsync();
        }
    }
}
