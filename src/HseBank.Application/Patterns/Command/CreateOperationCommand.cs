using System;
using System.Threading.Tasks;
using HseBank.Application.Patterns.Factory;
using HseBank.Core.Entities;
using HseBank.Core.Enums;
using HseBank.Core.Interfaces;

namespace HseBank.Application.Patterns.Command;

/// <summary>
/// Команда для создания новой финансовой операции.
/// Реализует паттерн Команда для инкапсуляции операции создания финансовой
/// операции.
/// </summary>
public class CreateOperationCommand : ICommand {
    private readonly IOperationRepository _operationRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly DomainFactory _domainFactory;
    private readonly OperationType _type;
    private readonly Guid _bankAccountId;
    private readonly decimal _amount;
    private readonly DateTime _date;
    private readonly string? _description;
    private readonly Guid? _categoryId;
    private Operation? _createdOperation;
    private BankAccount? _affectedAccount;

    /// <summary>
    /// Создает новую команду для создания финансовой операции.
    /// </summary>
    /// <param name="operationRepository">Репозиторий для работы с
    /// операциями.</param> <param name="accountRepository">Репозиторий для
    /// работы со счетами.</param> <param name="domainFactory">Фабрика для
    /// создания доменных объектов.</param> <param name="type">Тип операции
    /// (доход/расход).</param> <param name="bankAccountId">Идентификатор
    /// счета.</param> <param name="amount">Сумма операции.</param> <param
    /// name="date">Дата операции.</param> <param name="description">Описание
    /// операции.</param> <param name="categoryId">Идентификатор
    /// категории.</param>
    public CreateOperationCommand(IOperationRepository operationRepository,
                                  IAccountRepository accountRepository,
                                  DomainFactory domainFactory,
                                  OperationType type, Guid bankAccountId,
                                  decimal amount, DateTime date,
                                  string? description = null,
                                  Guid? categoryId = null) {
        _operationRepository = operationRepository;
        _accountRepository = accountRepository;
        _domainFactory = domainFactory;
        _type = type;
        _bankAccountId = bankAccountId;
        _amount = amount;
        _date = date;
        _description = description;
        _categoryId = categoryId;
    }

    /// <summary>
    /// Выполняет команду создания финансовой операции.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию создания
    /// операции.</returns>
    public async Task ExecuteAsync() {
        // Проверяем существование счета
        _affectedAccount =
            await _accountRepository.GetByIdAsync(_bankAccountId);
        if (_affectedAccount == null)
            throw new ArgumentException(
                $"Счет с ID {_bankAccountId} не найден");

        // Проверяем баланс для расходных операций
        if (_type == OperationType.Expense &&
            _affectedAccount.Balance < _amount)
            throw new Core.Exceptions.DomainException(
                "Недостаточно средств на счете для выполнения расхода");

        // Создаем операцию
        _createdOperation = _domainFactory.CreateOperation(
            _type, _bankAccountId, _amount, _date, _description, _categoryId);

        // Обновляем баланс счета
        if (_type == OperationType.Income)
            _affectedAccount.AddToBalance(_amount);
        else
            _affectedAccount.SubtractFromBalance(_amount);

        // Сохраняем изменения
        await _accountRepository.UpdateAsync(_affectedAccount);
        await _operationRepository.AddAsync(_createdOperation);
        await _operationRepository.SaveChangesAsync();
        await _accountRepository.SaveChangesAsync();
    }

    /// <summary>
    /// Отменяет команду создания финансовой операции.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию создания
    /// операции.</returns>
    public async Task UndoAsync() {
        if (_createdOperation != null && _affectedAccount != null) {
            // Отменяем изменение баланса
            if (_createdOperation.Type == OperationType.Income)
                _affectedAccount.SubtractFromBalance(_createdOperation.Amount);
            else
                _affectedAccount.AddToBalance(_createdOperation.Amount);

            await _accountRepository.UpdateAsync(_affectedAccount);
            await _operationRepository.DeleteAsync(_createdOperation.Id);

            await _accountRepository.SaveChangesAsync();
            await _operationRepository.SaveChangesAsync();
        }
    }
}
