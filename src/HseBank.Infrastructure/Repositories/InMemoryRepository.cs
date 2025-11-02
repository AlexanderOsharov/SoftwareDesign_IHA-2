using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using HseBank.Core.Interfaces;

namespace HseBank.Infrastructure.Repositories;

/// <summary>
/// Репозиторий в памяти для работы с сущностями.
/// Реализует базовый интерфейс репозитория с использованием in-memory хранилища.
/// </summary>
/// <typeparam name="T">Тип сущности.</typeparam>
public class InMemoryRepository<T> : IRepository<T> where T : class
{
    /// <summary>
    /// Словарь для хранения сущностей по их идентификаторам.
    /// </summary>
    private readonly ConcurrentDictionary<Guid, T> _entities = new();
    
    /// <summary>
    /// Функция для получения идентификатора из сущности.
    /// </summary>
    private readonly Func<T, Guid> _getIdFunc;

    /// <summary>
    /// Создает новый экземпляр in-memory репозитория.
    /// </summary>
    /// <param name="getIdFunc">Функция для получения идентификатора из сущности.</param>
    public InMemoryRepository(Func<T, Guid> getIdFunc)
    {
        _getIdFunc = getIdFunc ?? throw new ArgumentNullException(nameof(getIdFunc));
    }

    /// <summary>
    /// Получает сущность по уникальному идентификатору.
    /// </summary>
    /// <param name="id">Уникальный идентификатор сущности.</param>
    /// <returns>Найденная сущность или null, если не найдена.</returns>
    public async Task<T?> GetByIdAsync(Guid id)
    {
        return await Task.FromResult(_entities.TryGetValue(id, out var entity) ? entity : null);
    }

    /// <summary>
    /// Получает все сущности.
    /// </summary>
    /// <returns>Коллекция всех сущностей.</returns>
    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await Task.FromResult(_entities.Values);
    }

    /// <summary>
    /// Находит сущности по указанному предикату.
    /// </summary>
    /// <param name="predicate">Предикат для фильтрации сущностей.</param>
    /// <returns>Коллекция найденных сущностей.</returns>
    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
    {
        var compiledPredicate = predicate.Compile();
        return await Task.FromResult(_entities.Values.Where(compiledPredicate));
    }

    /// <summary>
    /// Добавляет новую сущность в репозиторий.
    /// </summary>
    /// <param name="entity">Добавляемая сущность.</param>
    public async Task AddAsync(T entity)
    {
        var id = _getIdFunc(entity);
        _entities.TryAdd(id, entity);
        await Task.CompletedTask;
    }

    /// <summary>
    /// Обновляет существующую сущность в репозитории.
    /// </summary>
    /// <param name="entity">Обновляемая сущность.</param>
    public async Task UpdateAsync(T entity)
    {
        var id = _getIdFunc(entity);
        _entities.AddOrUpdate(id, entity, (k, v) => entity);
        await Task.CompletedTask;
    }

    /// <summary>
    /// Удаляет сущность по уникальному идентификатору.
    /// </summary>
    /// <param name="id">Уникальный идентификатор удаляемой сущности.</param>
    public async Task DeleteAsync(Guid id)
    {
        _entities.TryRemove(id, out _);
        await Task.CompletedTask;
    }

    /// <summary>
    /// Сохраняет все изменения в репозитории.
    /// Для in-memory репозитория изменения сохраняются немедленно.
    /// </summary>
    /// <returns>0, так как для in-memory репозитория нет необходимости в явном сохранении изменений.</returns>
    public async Task<int> SaveChangesAsync()
    {
        return await Task.FromResult(0);
    }
}