using System.Threading.Tasks;
using HseBank.Application.Patterns.Factory;
using HseBank.Core.Entities;
using HseBank.Core.Interfaces;

namespace HseBank.Application.Patterns.Command;

/// <summary>
/// Команда для создания нового банковского счета.
/// Реализует паттерн Команда для инкапсуляции операции создания счета.
/// </summary>
public class CreateAccountCommand : ICommand {
    /// <summary>
    /// Репозиторий для работы с банковскими счетами.
    /// </summary>
    private readonly IAccountRepository _accountRepository;

    /// <summary>
    /// Фабрика для создания доменных объектов.
    /// </summary>
    private readonly DomainFactory _domainFactory;

    /// <summary>
    /// Название создаваемого счета.
    /// </summary>
    private readonly string _name;

    /// <summary>
    /// Начальный баланс создаваемого счета.
    /// </summary>
    private readonly decimal _initialBalance;

    /// <summary>
    /// Аккаунт
    /// </summary>
    private BankAccount? _createdAccount;

    /// <summary>
    /// Создает новую команду для создания банковского счета.
    /// </summary>
    /// <param name="accountRepository">Репозиторий для работы с банковскими
    /// счетами.</param> <param name="domainFactory">Фабрика для создания
    /// доменных объектов.</param> <param name="name">Название создаваемого
    /// счета.</param> <param name="initialBalance">Начальный баланс
    /// создаваемого счета.</param>
    public CreateAccountCommand(IAccountRepository accountRepository,
                                DomainFactory domainFactory, string name,
                                decimal initialBalance = 0) {
        _accountRepository = accountRepository;
        _domainFactory = domainFactory;
        _name = name;
        _initialBalance = initialBalance;
    }

    /// <summary>
    /// Выполняет команду создания банковского счета.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию создания
    /// счета.</returns>
    public async Task ExecuteAsync() {
        _createdAccount =
            _domainFactory.CreateBankAccount(_name, _initialBalance);
        await _accountRepository.AddAsync(_createdAccount);
        await _accountRepository.SaveChangesAsync();
    }

    /// <summary>
    /// Отменяет команду создания банковского счета.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию создания
    /// счета.</returns>
    public async Task UndoAsync() {
        if (_createdAccount != null) {
            await _accountRepository.DeleteAsync(_createdAccount.Id);
            await _accountRepository.SaveChangesAsync();
        }
    }
}
