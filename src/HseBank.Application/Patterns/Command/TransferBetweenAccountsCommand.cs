using System;
using System.Threading.Tasks;
using HseBank.Application.Patterns.Factory;
using HseBank.Core.Entities;
using HseBank.Core.Interfaces;

namespace HseBank.Application.Patterns.Command;

/// <summary>
/// Команда для перевода средств между счетами.
/// </summary>
public class TransferBetweenAccountsCommand : ICommand {
    private readonly IAccountRepository _accountRepository;
    private readonly IOperationRepository _operationRepository;
    private readonly DomainFactory _domainFactory;
    private readonly Guid _fromAccountId;
    private readonly Guid _toAccountId;
    private readonly decimal _amount;
    private readonly DateTime _date;
    private readonly string? _description;

    private Operation? _withdrawalOperation;
    private Operation? _depositOperation;

    public TransferBetweenAccountsCommand(
        IAccountRepository accountRepository,
        IOperationRepository operationRepository, DomainFactory domainFactory,
        Guid fromAccountId, Guid toAccountId, decimal amount, DateTime date,
        string? description = null) {
        _accountRepository = accountRepository;
        _operationRepository = operationRepository;
        _domainFactory = domainFactory;
        _fromAccountId = fromAccountId;
        _toAccountId = toAccountId;
        _amount = amount;
        _date = date;
        _description = description;
    }

    public async Task ExecuteAsync() {
        // Получаем счета
        var fromAccount = await _accountRepository.GetByIdAsync(_fromAccountId);
        var toAccount = await _accountRepository.GetByIdAsync(_toAccountId);

        if (fromAccount == null)
            throw new ArgumentException(
                $"Исходный счет с ID {_fromAccountId} не найден");

        if (toAccount == null)
            throw new ArgumentException(
                $"Целевой счет с ID {_toAccountId} не найден");

        if (fromAccount.Balance < _amount)
            throw new InvalidOperationException(
                "Недостаточно средств на исходном счете");

        // Создаем операцию списания
        _withdrawalOperation = _domainFactory.CreateOperation(
            Core.Enums.OperationType.Expense, _fromAccountId, _amount, _date,
            _description ?? $"Перевод на счет {toAccount.Name}",
            null);  // Категория для переводов может быть специальной

        // Создаем операцию зачисления
        _depositOperation = _domainFactory.CreateOperation(
            Core.Enums.OperationType.Income, _toAccountId, _amount, _date,
            _description ?? $"Перевод со счета {fromAccount.Name}", null);

        // Обновляем балансы
        fromAccount.SubtractFromBalance(_amount);
        toAccount.AddToBalance(_amount);

        // Сохраняем изменения
        await _accountRepository.UpdateAsync(fromAccount);
        await _accountRepository.UpdateAsync(toAccount);
        await _operationRepository.AddAsync(_withdrawalOperation);
        await _operationRepository.AddAsync(_depositOperation);

        await _accountRepository.SaveChangesAsync();
        await _operationRepository.SaveChangesAsync();
    }

    public async Task UndoAsync() {
        if (_withdrawalOperation != null && _depositOperation != null) {
            // Отменяем операции
            var fromAccount =
                await _accountRepository.GetByIdAsync(_fromAccountId);
            var toAccount = await _accountRepository.GetByIdAsync(_toAccountId);

            if (fromAccount != null && toAccount != null) {
                // Возвращаем средства
                fromAccount.AddToBalance(_amount);
                toAccount.SubtractFromBalance(_amount);

                await _accountRepository.UpdateAsync(fromAccount);
                await _accountRepository.UpdateAsync(toAccount);
            }

            // Удаляем операции
            await _operationRepository.DeleteAsync(_withdrawalOperation.Id);
            await _operationRepository.DeleteAsync(_depositOperation.Id);

            await _accountRepository.SaveChangesAsync();
            await _operationRepository.SaveChangesAsync();
        }
    }
}
