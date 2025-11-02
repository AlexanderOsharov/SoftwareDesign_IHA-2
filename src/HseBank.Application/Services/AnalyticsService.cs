using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HseBank.Core.Entities;
using HseBank.Core.Enums;
using HseBank.Core.Interfaces;

namespace HseBank.Application.Services;

/// <summary>
/// Сервис для проведения финансовой аналитики.
/// Реализует интерфейс IAnalyticsService для предоставления методов аналитики.
/// </summary>
public class AnalyticsService : IAnalyticsService
{
    private readonly IAccountRepository _accountRepository;
    private readonly IOperationRepository _operationRepository;
    private readonly ICategoryRepository _categoryRepository;

    /// <summary>
    /// Создает новый экземпляр сервиса для проведения финансовой аналитики.
    /// </summary>
    /// <param name="accountRepository">Репозиторий для работы с банковскими счетами.</param>
    /// <param name="operationRepository">Репозиторий для работы с финансовыми операциями.</param>
    /// <param name="categoryRepository">Репозиторий для работы с категориями.</param>
    public AnalyticsService(IAccountRepository accountRepository,
                            IOperationRepository operationRepository,
                            ICategoryRepository categoryRepository)
    {
        _accountRepository = accountRepository;
        _operationRepository = operationRepository;
        _categoryRepository = categoryRepository;
    }

    /// <summary>
    /// Рассчитывает разницу между доходами и расходами за указанный период.
    /// </summary>
    /// <param name="startDate">Начальная дата периода.</param>
    /// <param name="endDate">Конечная дата периода.</param>
    /// <returns>Разница между доходами и расходами.</returns>
    public async Task<decimal> GetBalanceDifferenceForPeriodAsync(DateTime startDate,
                                                                  DateTime endDate,
                                                                  Guid? bankAccountId = null)
    {
        var operations = await _operationRepository.GetByDateRangeAsync(startDate, endDate);

        if (bankAccountId.HasValue)
            operations = operations.Where(o => o.BankAccountId == bankAccountId.Value);

        var income = operations.Where(o => o.Type == OperationType.Income).Sum(o => o.Amount);
        var expenses = operations.Where(o => o.Type == OperationType.Expense).Sum(o => o.Amount);

        return income - expenses;
    }

    /// <summary>
    /// Группирует доходы по категориям за указанный период.
    /// </summary>
    /// <param name="startDate">Начальная дата периода.</param>
    /// <param name="endDate">Конечная дата периода.</param>
    /// <returns>Словарь, где ключ - название категории, значение - сумма доходов.</returns>
    public async Task<Dictionary<string, decimal>> GetIncomeByCategoryAsync(
        DateTime startDate, DateTime endDate, Guid? bankAccountId = null)
    {
        var incomeOperations = (await _operationRepository.GetByDateRangeAsync(startDate, endDate))
                                   .Where(o => o.Type == OperationType.Income && o.CategoryId.HasValue);

        if (bankAccountId.HasValue)
            incomeOperations = incomeOperations.Where(o => o.BankAccountId == bankAccountId.Value);

        var result = new Dictionary<string, decimal>();

        foreach (var operation in incomeOperations)
        {
            if (operation.CategoryId.HasValue)
            {
                var category = await _categoryRepository.GetByIdAsync(operation.CategoryId.Value);
                if (category != null)
                {
                    if (!result.ContainsKey(category.Name))
                        result[category.Name] = 0;
                    result[category.Name] += operation.Amount;
                }
            }
        }

        return result;
    }

    /// <summary>
    /// Группирует расходы по категориям за указанный период.
    /// </summary>
    /// <param name="startDate">Начальная дата периода.</param>
    /// <param name="endDate">Конечная дата периода.</param>
    /// <returns>Словарь, где ключ - название категории, значение - сумма расходов.</returns>
    public async Task<Dictionary<string, decimal>> GetExpensesByCategoryAsync(
        DateTime startDate, DateTime endDate, Guid? bankAccountId = null)
    {
        var expenseOperations =
            (await _operationRepository.GetByDateRangeAsync(startDate, endDate))
                .Where(o => o.Type == OperationType.Expense && o.CategoryId.HasValue);

        if (bankAccountId.HasValue)
            expenseOperations = expenseOperations.Where(o => o.BankAccountId == bankAccountId.Value);

        var result = new Dictionary<string, decimal>();

        foreach (var operation in expenseOperations)
        {
            if (operation.CategoryId.HasValue)
            {
                var category = await _categoryRepository.GetByIdAsync(operation.CategoryId.Value);
                if (category != null)
                {
                    if (!result.ContainsKey(category.Name))
                        result[category.Name] = 0;
                    result[category.Name] += operation.Amount;
                }
            }
        }

        return result;
    }

    /// <summary>
    /// Получает текущие балансы всех счетов.
    /// </summary>
    /// <returns>Словарь, где ключ - идентификатор счета, значение - текущий баланс.</returns>
    public async Task<Dictionary<Guid, decimal>> GetAccountBalancesAsync()
    {
        var accounts = await _accountRepository.GetAllAsync();
        return accounts.ToDictionary(a => a.Id, a => a.Balance);
    }

    /// <summary>
    /// Пересчитывает балансы всех счетов на основе начального баланса и истории операций.
    /// </summary>
    public async Task RecalculateBalancesAsync()
    {
        var accounts = await _accountRepository.GetAllAsync();
        var operations = await _operationRepository.GetAllAsync();

        // Создаем словарь для хранения пересчитанного баланса каждого счета
        var recalculatedBalances = new Dictionary<Guid, decimal>();

        // Инициализируем балансы начальными значениями из счетов
        foreach (var account in accounts)
        {
            recalculatedBalances[account.Id] = account.InitialBalance;
        }

        // Пересчитываем балансы на основе операций
        foreach (var operation in operations)
        {
            if (recalculatedBalances.ContainsKey(operation.BankAccountId))
            {
                if (operation.Type == OperationType.Income)
                    recalculatedBalances[operation.BankAccountId] += operation.Amount;
                else
                    recalculatedBalances[operation.BankAccountId] -= operation.Amount;
            }
        }

        // Обновляем балансы счетов
        foreach (var account in accounts)
        {
            if (recalculatedBalances.TryGetValue(account.Id, out var calculatedBalance))
            {
                // Используем метод для установки баланса
                account.SetBalance(calculatedBalance);
                await _accountRepository.UpdateAsync(account);
            }
        }

        await _accountRepository.SaveChangesAsync();
    }
}
