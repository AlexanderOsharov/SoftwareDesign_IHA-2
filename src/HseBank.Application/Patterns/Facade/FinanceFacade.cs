using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HseBank.Application.Services;
using HseBank.Application.Patterns.Command;
using HseBank.Application.Patterns.Factory;
using HseBank.Core.Entities;
using HseBank.Core.Enums;
using HseBank.Core.Interfaces;

namespace HseBank.Application.Patterns.Facade;

/// <summary>
/// Фасад для работы с финансовой системой.
/// Реализует паттерн Фасад для предоставления унифицированного интерфейса к сложной подсистеме
/// учета финансов.
/// </summary>
public class FinanceFacade
{
    /// <summary>
    /// Репозиторий для работы с банковскими счетами.
    /// </summary>
    private readonly IAccountRepository _accountRepository;

    /// <summary>
    /// Репозиторий для работы с категориями.
    /// </summary>
    private readonly ICategoryRepository _categoryRepository;

    /// <summary>
    /// Репозиторий для работы с финансовymi операциями.
    /// </summary>
    private readonly IOperationRepository _operationRepository;

    /// <summary>
    /// Сервис для проведения финансовой аналитики.
    /// </summary>
    private readonly IAnalyticsService _analyticsService;

    /// <summary>
    /// Фабрика для создания доменных объектов.
    /// </summary>
    private readonly DomainFactory _domainFactory;

    /// <summary>
    /// Инвокер команд для управления выполнением команд.
    /// </summary>
    private readonly CommandInvoker _commandInvoker;

    /// <summary>
    /// Создает новый экземпляр фасада для работы с финансовой системой.
    /// </summary>
    /// <param name="accountRepository">Репозиторий для работы с банковскими счетами.</param>
    /// <param name="categoryRepository">Репозиторий для работы с категориями.</param>
    /// <param name="operationRepository">Репозиторий для работы с финансовymi операциями.</param>
    /// <param name="analyticsService">Сервис для проведения финансовой аналитики.</param>
    /// <param name="domainFactory">Фабрика для создания доменных объектов.</param>
    /// <param name="commandInvoker">Инвокер команд для управления выполнением команд.</param>
    public FinanceFacade(IAccountRepository accountRepository, ICategoryRepository categoryRepository,
                         IOperationRepository operationRepository, IAnalyticsService analyticsService,
                         DomainFactory domainFactory, CommandInvoker commandInvoker)
    {
        _accountRepository = accountRepository;
        _categoryRepository = categoryRepository;
        _operationRepository = operationRepository;
        _analyticsService = analyticsService;
        _domainFactory = domainFactory;
        _commandInvoker = commandInvoker;
    }

    // Операции со счетами
    /// <summary>
    /// Создает новый банковский счет с указанным названием и начальным балансом.
    /// </summary>
    /// <param name="name">Название создаваемого счета.</param>
    /// <param name="initialBalance">Начальный баланс счета (по умолчанию 0).</param>
    /// <returns>Новый экземпляр банковского счета.</returns>
    public async Task<BankAccount> CreateAccountAsync(string name, decimal initialBalance = 0)
    {
        var account = _domainFactory.CreateBankAccount(name, initialBalance);
        await _accountRepository.AddAsync(account);
        await _accountRepository.SaveChangesAsync();
        return account;
    }

    /// <summary>
    /// Получает все банковские счета.
    /// </summary>
    /// <returns>Коллекция всех банковских счетов.</returns>
    public async Task<IEnumerable<BankAccount>> GetAllAccountsAsync()
    {
        return await _accountRepository.GetAllAsync();
    }

    /// <summary>
    /// Получает банковский счет по уникальному идентификатору.
    /// </summary>
    /// <param name="id">Уникальный идентификатор счета.</param>
    /// <returns>Найденный счет или выбрасывает исключение если счет не найден.</returns>
    /// <exception cref="KeyNotFoundException">Выбрасывается если счет с указанным идентификатором не
    /// найден.</exception>
    public async Task<BankAccount> GetAccountByIdAsync(Guid id)
    {
        var account = await _accountRepository.GetByIdAsync(id);
        if (account == null)
            throw new KeyNotFoundException($"Счет с ID {id} не найден");

        return account;
    }

    /// <summary>
    /// Обновляет название банковского счета.
    /// </summary>
    /// <param name="id">Уникальный идентификатор счета.</param>
    /// <param name="newName">Новое название счета.</param>
    public async Task UpdateAccountAsync(Guid id, string newName)
    {
        var account = await GetAccountByIdAsync(id);
        account.UpdateName(newName);
        await _accountRepository.UpdateAsync(account);
        await _accountRepository.SaveChangesAsync();
    }

    /// <summary>
    /// Удаляет банковский счет по уникальному идентификатору.
    /// </summary>
    /// <param name="id">Уникальный идентификатор удаляемого счета.</param>
    public async Task DeleteAccountAsync(Guid id)
    {
        await _accountRepository.DeleteAsync(id);
        await _accountRepository.SaveChangesAsync();
    }

    // Операции с категориями
    /// <summary>
    /// Создает новую категорию финансовых операций с указанным типом и названием.
    /// </summary>
    /// <param name="type">Тип категории (доход/расход).</param>
    /// <param name="name">Название категории.</param>
    /// <returns>Новый экземпляр категории.</returns>
    public async Task<Category> CreateCategoryAsync(CategoryType type, string name)
    {
        var category = _domainFactory.CreateCategory(type, name);
        await _categoryRepository.AddAsync(category);
        await _categoryRepository.SaveChangesAsync();
        return category;
    }

    /// <summary>
    /// Получает все категории финансовых операций.
    /// </summary>
    /// <returns>Коллекция всех категорий.</returns>
    public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
    {
        return await _categoryRepository.GetAllAsync();
    }

    /// <summary>
    /// Получает все категории указанного типа.
    /// </summary>
    /// <param name="type">Тип категорий (доход/расход).</param>
    /// <returns>Коллекция категорий указанного типа.</returns>
    public async Task<IEnumerable<Category>> GetCategoriesByTypeAsync(CategoryType type)
    {
        return await _categoryRepository.GetByTypeAsync(type);
    }

    /// <summary>
    /// Получает категорию по уникальному идентификатору.
    /// </summary>
    /// <param name="id">Уникальный идентификатор категории.</param>
    /// <returns>Найденная категория или выбрасывает исключение если категория не найдена.</returns>
    /// <exception cref="KeyNotFoundException">Выбрасывается если категория с указанным
    /// идентификатором не найдена.</exception>
    public async Task<Category> GetCategoryByIdAsync(Guid id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null)
            throw new KeyNotFoundException($"Категория с ID {id} не найдена");

        return category;
    }

    /// <summary>
    /// Обновляет категорию с указанным идентификатором.
    /// </summary>
    /// <param name="id">Уникальный идентификатор обновляемой категории.</param>
    /// <param name="type">Новый тип категории.</param>
    /// <param name="name">Новое название категории.</param>
    public async Task UpdateCategoryAsync(Guid id, CategoryType type, string name)
    {
        var category = await GetCategoryByIdAsync(id);
        category.Update(type, name);
        await _categoryRepository.UpdateAsync(category);
        await _categoryRepository.SaveChangesAsync();
    }

    /// <summary>
    /// Удаляет категорию по уникальному идентификатору.
    /// </summary>
    /// <param name="id">Уникальный идентификатор удаляемой категории.</param>
    public async Task DeleteCategoryAsync(Guid id)
    {
        await _categoryRepository.DeleteAsync(id);
        await _categoryRepository.SaveChangesAsync();
    }

    // Операции с финансовymi операциями
    /// <summary>
    /// Создает новую финансовую операцию с указанными параметрами.
    /// Проверяет наличие достаточных средств при создании расхода.
    /// Обновляет баланс счёта до сохранения операции для обеспечения согласованности.
    /// </summary>
    /// <param name="type">Тип операции (доход/расход).</param>
    /// <param name="bankAccountId">Идентификатор счета.</param>
    /// <param name="amount">Сумма операции.</param>
    /// <param name="date">Дата операции.</param>
    /// <param name="description">Описание операции (опционально).</param>
    /// <param name="categoryId">Идентификатор категории (опционально).</param>
    /// <returns>Новый экземпляр финансовой операции.</returns>
    /// <exception cref="Core.Exceptions.DomainException">Выбрасывается если недостаточно средств для
    /// расхода.</exception>
    public async Task<Operation> CreateOperationAsync(OperationType type, Guid bankAccountId,
                                                      decimal amount, DateTime date,
                                                      string? description = null,
                                                      Guid? categoryId = null)
    {
        if (amount <= 0)
            throw new Core.Exceptions.DomainException("Сумма операции должна быть положительной");

        var account = await GetAccountByIdAsync(bankAccountId);

        if (type == OperationType.Expense)
        {
            if (account.Balance < amount)
                throw new Core.Exceptions.DomainException(
                    "Недостаточно средств на счете для выполнения расхода");

            account.SubtractFromBalance(amount);
        }
        else
        {
            account.AddToBalance(amount);
        }

        // Сохраняем обновлённый баланс
        await _accountRepository.UpdateAsync(account);
        await _accountRepository.SaveChangesAsync();

        // Создаём и сохраняем операцию
        var operation =
            _domainFactory.CreateOperation(type, bankAccountId, amount, date, description, categoryId);
        await _operationRepository.AddAsync(operation);
        await _operationRepository.SaveChangesAsync();

        return operation;
    }

    /// <summary>
    /// Получает все финансовые операции.
    /// </summary>
    /// <returns>Коллекция всех финансовых операций.</returns>
    public async Task<IEnumerable<Operation>> GetAllOperationsAsync()
    {
        return await _operationRepository.GetAllAsync();
    }

    /// <summary>
    /// Получает финансовую операцию по уникальному идентификатору.
    /// </summary>
    /// <param name="id">Уникальный идентификатор операции.</param>
    /// <returns>Найденная операция или выбрасывает исключение если операция не найдена.</returns>
    /// <exception cref="KeyNotFoundException">Выбрасывается если операция с указанным идентификатором
    /// не найдена.</exception>
    public async Task<Operation> GetOperationByIdAsync(Guid id)
    {
        var operation = await _operationRepository.GetByIdAsync(id);
        if (operation == null)
            throw new KeyNotFoundException($"Операция с ID {id} не найдена");

        return operation;
    }

    /// <summary>
    /// Получает все операции по идентификатору счета.
    /// </summary>
    /// <param name="accountId">Идентификатор счета.</param>
    /// <returns>Коллекция операций для указанного счета.</returns>
    public async Task<IEnumerable<Operation>> GetOperationsByAccountAsync(Guid accountId)
    {
        return await _operationRepository.GetByAccountAsync(accountId);
    }

    /// <summary>
    /// Получает все операции за указанный период времени.
    /// </summary>
    /// <param name="startDate">Начальная дата периода.</param>
    /// <param name="endDate">Конечная дата периода.</param>
    /// <returns>Коллекция операций за указанный период.</returns>
    public async Task<IEnumerable<Operation>> GetOperationsByDateRangeAsync(DateTime startDate,
                                                                            DateTime endDate)
    {
        return await _operationRepository.GetByDateRangeAsync(startDate, endDate);
    }

    /// <summary>
    /// Удаляет финансовую операцию по уникальному идентификатору и корректирует баланс счёта.
    /// </summary>
    /// <param name="id">Уникальный идентификатор удаляемой операции.</param>
    public async Task DeleteOperationAsync(Guid id)
    {
        var operation = await GetOperationByIdAsync(id);

        var account = await GetAccountByIdAsync(operation.BankAccountId);
        if (operation.Type == OperationType.Income)
            account.SubtractFromBalance(operation.Amount);
        else
            account.AddToBalance(operation.Amount);

        await _accountRepository.UpdateAsync(account);
        await _accountRepository.SaveChangesAsync();

        await _operationRepository.DeleteAsync(id);
        await _operationRepository.SaveChangesAsync();
    }

    // Аналитические операции
    /// <summary>
    /// Рассчитывает разницу между доходами и расходами за указанный период.
    /// </summary>
    /// <param name="startDate">Начальная дата периода.</param>
    /// <param name="endDate">Конечная дата периода.</param>
    /// <param name="bankAccountId">Опциональный идентификатор счета для фильтрации.</param>
    /// <returns>Разница между доходами и расходами.</returns>
    public async Task<decimal> GetBalanceDifferenceForPeriodAsync(DateTime startDate,
                                                                  DateTime endDate,
                                                                  Guid? bankAccountId = null)
    {
        return await _analyticsService.GetBalanceDifferenceForPeriodAsync(startDate, endDate,
                                                                          bankAccountId);
    }

    /// <summary>
    /// Группирует доходы по категориям за указанный период.
    /// </summary>
    /// <param name="startDate">Начальная дата периода.</param>
    /// <param name="endDate">Конечная дата периода.</param>
    /// <param name="bankAccountId">Опциональный идентификатор счета для фильтрации.</param>
    /// <returns>Словарь группировки доходов по категориям.</returns>
    public async Task<Dictionary<string, decimal>> GetIncomeByCategoryAsync(
        DateTime startDate, DateTime endDate, Guid? bankAccountId = null)
    {
        return await _analyticsService.GetIncomeByCategoryAsync(startDate, endDate, bankAccountId);
    }

    /// <summary>
    /// Группирует расходы по категориям за указанный период.
    /// </summary>
    /// <param name="startDate">Начальная дата периода.</param>
    /// <param name="endDate">Конечная дата периода.</param>
    /// <param name="bankAccountId">Опциональный идентификатор счета для фильтрации.</param>
    /// <returns>Словарь группировки расходов по категориям.</returns>
    public async Task<Dictionary<string, decimal>> GetExpensesByCategoryAsync(
        DateTime startDate, DateTime endDate, Guid? bankAccountId = null)
    {
        return await _analyticsService.GetExpensesByCategoryAsync(startDate, endDate, bankAccountId);
    }

    /// <summary>
    /// Пересчитывает балансы всех счетов на основе истории операций.
    /// </summary>
    public async Task RecalculateBalancesAsync()
    {
        await _analyticsService.RecalculateBalancesAsync();
    }

    /// <summary>
    /// Выполняет перевод средств между счетами.
    /// </summary>
    public async Task TransferBetweenAccountsAsync(Guid fromAccountId, Guid toAccountId,
                                                   decimal amount, DateTime date,
                                                   string? description = null)
    {
        if (amount <= 0)
            throw new Core.Exceptions.DomainException("Сумма перевода должна быть положительной");

        if (fromAccountId == toAccountId)
            throw new Core.Exceptions.DomainException("Нельзя переводить средства на тот же счет");

        var fromAccount = await GetAccountByIdAsync(fromAccountId);
        var toAccount = await GetAccountByIdAsync(toAccountId);

        if (fromAccount.Balance < amount)
            throw new Core.Exceptions.DomainException("Недостаточно средств на исходном счете");

        // Создаем команду перевода
        var transferCommand =
            new TransferBetweenAccountsCommand(_accountRepository, _operationRepository, _domainFactory,
                                               fromAccountId, toAccountId, amount, date, description);

        await transferCommand.ExecuteAsync();
    }

    /// <summary>
    /// Получает расширенный отчет о финансовом здоровье.
    /// </summary>
    public async Task<FinancialHealthReport> GetFinancialHealthReportAsync(Guid? accountId = null)
    {
        var analyticsService =
            new AdvancedAnalyticsService(_accountRepository, _operationRepository, _categoryRepository);
        return await analyticsService.GetFinancialHealthReportAsync(accountId);
    }

    /// <summary>
    /// Обнаруживает потенциальные переводы между счетами.
    /// </summary>
    public async Task<List<DetectedTransfer>> DetectTransfersAsync(DateTime startDate,
                                                                   DateTime endDate)
    {
        var analyticsService =
            new AdvancedAnalyticsService(_accountRepository, _operationRepository, _categoryRepository);
        return await analyticsService.DetectTransfersAsync(startDate, endDate);
    }

    /// <summary>
    /// Получает детальный анализ по категориям.
    /// </summary>
    public async Task<CategoryAnalysisReport> GetCategoryAnalysisAsync(DateTime startDate,
                                                                       DateTime endDate,
                                                                       Guid? accountId = null)
    {
        var analyticsService =
            new AdvancedAnalyticsService(_accountRepository, _operationRepository, _categoryRepository);
        return await analyticsService.GetCategoryAnalysisAsync(startDate, endDate, accountId);
    }

    /// <summary>
    /// Получает финансовый прогноз.
    /// </summary>
    public async Task<FinancialForecast> GetFinancialForecastAsync(int monthsToPredict = 6)
    {
        var analyticsService =
            new AdvancedAnalyticsService(_accountRepository, _operationRepository, _categoryRepository);
        return await analyticsService.GetFinancialForecastAsync(monthsToPredict);
    }
}
