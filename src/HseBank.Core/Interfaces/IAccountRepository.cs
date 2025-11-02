using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HseBank.Core.Entities;

namespace HseBank.Core.Interfaces;

/// <summary>
/// Интерфейс репозитория для работы с банковскими счетами.
/// </summary>
public interface IAccountRepository : IRepository<BankAccount>
{
    /// <summary>
    /// Получает банковский счет по названию.
    /// </summary>
    /// <param name="name">Название счета.</param>
    /// <returns>Найденный счет или null, если не найден.</returns>
    Task<BankAccount?> GetByNameAsync(string name);

    /// <summary>
    /// Получает все счета с балансом больше указанного значения.
    /// </summary>
    /// <param name="balance">Минимальный баланс для фильтрации.</param>
    /// <returns>Коллекция счетов с балансом больше указанного значения.</returns>
    Task<IEnumerable<BankAccount>> GetAccountsWithBalanceGreaterThanAsync(decimal balance);
}
