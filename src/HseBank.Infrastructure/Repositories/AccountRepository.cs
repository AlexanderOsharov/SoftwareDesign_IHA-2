using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HseBank.Core.Entities;
using HseBank.Core.Interfaces;

namespace HseBank.Infrastructure.Repositories;

/// <summary>
/// Репозиторий для работы с банковскими счетами.
/// Реализует интерфейс IAccountRepository с использованием in-memory хранилища.
/// </summary>
public class AccountRepository : IAccountRepository
{
    /// <summary>
    /// Базовый in-memory репозиторий для работы с банковскими счетами.
    /// </summary>
    private readonly InMemoryRepository<BankAccount> _repository;

    /// <summary>
    /// Создает новый экземпляр репозитория для работы с банковскими счетами.
    /// </summary>
    public AccountRepository()
    {
        _repository = new InMemoryRepository<BankAccount>(account => account.Id);
    }

    /// <summary>
    /// Получает банковский счет по уникальному идентификатору.
    /// </summary>
    /// <param name="id">Уникальный идентификатор счета.</param>
    /// <returns>Найденный счет или null, если не найден.</returns>
    public async Task<BankAccount?> GetByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }

    /// <summary>
    /// Получает все банковские счета.
    /// </summary>
    /// <returns>Коллекция всех банковских счетов.</returns>
    public async Task<IEnumerable<BankAccount>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    /// <summary>
    /// Находит банковские счета по указанному предикату.
    /// </summary>
    /// <param name="predicate">Предикат для фильтрации счетов.</param>
    /// <returns>Коллекция найденных счетов.</returns>
    public async Task<IEnumerable<BankAccount>> FindAsync(System.Linq.Expressions.Expression<Func<BankAccount, bool>> predicate)
    {
        return await _repository.FindAsync(predicate);
    }

    /// <summary>
    /// Добавляет новый банковский счет в репозиторий.
    /// </summary>
    /// <param name="entity">Добавляемый счет.</param>
    public async Task AddAsync(BankAccount entity)
    {
        await _repository.AddAsync(entity);
    }

    /// <summary>
    /// Обновляет существующий банковский счет в репозитории.
    /// </summary>
    /// <param name="entity">Обновляемый счет.</param>
    public async Task UpdateAsync(BankAccount entity)
    {
        await _repository.UpdateAsync(entity);
    }

    /// <summary>
    /// Удаляет банковский счет по уникальному идентификатору.
    /// </summary>
    /// <param name="id">Уникальный идентификатор удаляемого счета.</param>
    public async Task DeleteAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }

    /// <summary>
    /// Сохраняет все изменения в репозитории.
    /// </summary>
    /// <returns>Количество затронутых строк (всегда 0 для in-memory репозитория).</returns>
    public async Task<int> SaveChangesAsync()
    {
        return await _repository.SaveChangesAsync();
    }

    /// <summary>
    /// Получает банковский счет по названию.
    /// </summary>
    /// <param name="name">Название счета для поиска.</param>
    /// <returns>Найденный счет или null, если счет с таким названием не найден.</returns>
    public async Task<BankAccount?> GetByNameAsync(string name)
    {
        var accounts = await GetAllAsync();
        return accounts.FirstOrDefault(a => a.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Получает все счета с балансом больше указанного значения.
    /// </summary>
    /// <param name="balance">Минимальный баланс для фильтрации.</param>
    /// <returns>Коллекция счетов с балансом больше указанного значения.</returns>
    public async Task<IEnumerable<BankAccount>> GetAccountsWithBalanceGreaterThanAsync(decimal balance)
    {
        var accounts = await GetAllAsync();
        return accounts.Where(a => a.Balance > balance);
    }
}