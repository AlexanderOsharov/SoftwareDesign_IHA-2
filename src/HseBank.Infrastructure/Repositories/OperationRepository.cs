using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HseBank.Core.Entities;
using HseBank.Core.Enums;
using HseBank.Core.Interfaces;

namespace HseBank.Infrastructure.Repositories;

/// <summary>
/// Репозиторий для работы с финансовыми операциями.
/// Реализует интерфейс IOperationRepository с использованием in-memory хранилища.
/// </summary>
public class OperationRepository : IOperationRepository
{
    /// <summary>
    /// Базовый in-memory репозиторий для работы с операциями.
    /// </summary>
    private readonly InMemoryRepository<Operation> _repository;

    /// <summary>
    /// Создает новый экземпляр репозитория для работы с финансовыми операциями.
    /// </summary>
    public OperationRepository()
    {
        _repository = new InMemoryRepository<Operation>(operation => operation.Id);
    }

    /// <summary>
    /// Получает финансовую операцию по уникальному идентификатору.
    /// </summary>
    /// <param name="id">Уникальный идентификатор операции.</param>
    /// <returns>Найденная операция или null, если не найдена.</returns>
    public async Task<Operation?> GetByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }

    /// <summary>
    /// Получает все финансовые операции.
    /// </summary>
    /// <returns>Коллекция всех операций.</returns>
    public async Task<IEnumerable<Operation>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    /// <summary>
    /// Находит финансовые операции по указанному предикату.
    /// </summary>
    /// <param name="predicate">Предикат для фильтрации операций.</param>
    /// <returns>Коллекция найденных операций.</returns>
    public async Task<IEnumerable<Operation>> FindAsync(System.Linq.Expressions.Expression<Func<Operation, bool>> predicate)
    {
        return await _repository.FindAsync(predicate);
    }

    /// <summary>
    /// Добавляет новую финансовую операцию в репозиторий.
    /// </summary>
    /// <param name="entity">Добавляемая операция.</param>
    public async Task AddAsync(Operation entity)
    {
        await _repository.AddAsync(entity);
    }

    /// <summary>
    /// Обновляет существующую финансовую операцию в репозитории.
    /// </summary>
    /// <param name="entity">Обновляемая операция.</param>
    public async Task UpdateAsync(Operation entity)
    {
        await _repository.UpdateAsync(entity);
    }

    /// <summary>
    /// Удаляет финансовую операцию по уникальному идентификатору.
    /// </summary>
    /// <param name="id">Уникальный идентификатор удаляемой операции.</param>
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
    /// Получает все операции по идентификатору счета.
    /// </summary>
    /// <param name="accountId">Идентификатор счета.</param>
    /// <returns>Коллекция операций для указанного счета.</returns>
    public async Task<IEnumerable<Operation>> GetByAccountAsync(Guid accountId)
    {
        var operations = await GetAllAsync();
        return operations.Where(o => o.BankAccountId == accountId);
    }

    /// <summary>
    /// Получает все операции по идентификатору категории.
    /// </summary>
    /// <param name="categoryId">Идентификатор категории.</param>
    /// <returns>Коллекция операций для указанной категории.</returns>
    public async Task<IEnumerable<Operation>> GetByCategoryAsync(Guid categoryId)
    {
        var operations = await GetAllAsync();
        return operations.Where(o => o.CategoryId == categoryId);
    }

    /// <summary>
    /// Получает все операции за указанный период времени.
    /// </summary>
    /// <param name="startDate">Начальная дата периода.</param>
    /// <param name="endDate">Конечная дата периода.</param>
    /// <returns>Коллекция операций за указанный период.</returns>
    public async Task<IEnumerable<Operation>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var operations = await GetAllAsync();
        return operations.Where(o => o.Date >= startDate && o.Date <= endDate);
    }

    /// <summary>
    /// Получает все операции указанного типа.
    /// </summary>
    /// <param name="type">Тип операций (доход/расход).</param>
    /// <returns>Коллекция операций указанного типа.</returns>
    public async Task<IEnumerable<Operation>> GetByTypeAsync(OperationType type)
    {
        var operations = await GetAllAsync();
        return operations.Where(o => o.Type == type);
    }
}