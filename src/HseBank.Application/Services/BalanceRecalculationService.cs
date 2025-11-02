using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HseBank.Core.Interfaces;

namespace HseBank.Application.Services;

/// <summary>
/// Сервис для пересчета балансов банковских счетов.
/// Обеспечивает корректное восстановление балансов на основе истории операций.
/// </summary>
public class BalanceRecalculationService
{
    private readonly IAccountRepository _accountRepository;
    private readonly IOperationRepository _operationRepository;

    /// <summary>
    /// Создает новый экземпляр сервиса пересчета балансов.
    /// </summary>
    /// <param name="accountRepository">Репозиторий для работы с банковскими счетами.</param>
    /// <param name="operationRepository">Репозиторий для работы с финансовыми операциями.</param>
    public BalanceRecalculationService(IAccountRepository accountRepository,
                                       IOperationRepository operationRepository)
    {
        _accountRepository = accountRepository;
        _operationRepository = operationRepository;
    }

    /// <summary>
    /// Пересчитывает балансы всех банковских счетов на основе истории операций.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию пересчета балансов.</returns>
    public async Task RecalculateAllBalancesAsync()
    {
        var accounts = await _accountRepository.GetAllAsync();
        var operations = await _operationRepository.GetAllAsync();

        // Создаем словарь для хранения пересчитанного баланса каждого счета
        var recalculatedBalances = accounts.ToDictionary(a => a.Id,
                                                         _ => 0m);

        // Пересчитываем балансы на основе операций
        foreach (var operation in operations)
        {
            if (recalculatedBalances.ContainsKey(operation.BankAccountId))
            {
                if (operation.Type == Core.Enums.OperationType.Income)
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
