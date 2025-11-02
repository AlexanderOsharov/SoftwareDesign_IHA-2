using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace HseBank.Core.Interfaces;

/// <summary>
/// Базовый интерфейс репозитория для работы с сущностями.
/// </summary>
/// <typeparam name="T">Тип сущности.</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Получает сущность по уникальному идентификатору.
    /// </summary>
    /// <param name="id">Уникальный идентификатор сущности.</param>
    /// <returns>Найденная сущность или null, если не найдена.</returns>
    Task<T?> GetByIdAsync(Guid id);
    
    /// <summary>
    /// Получает все сущности.
    /// </summary>
    /// <returns>Коллекция всех сущностей.</returns>
    Task<IEnumerable<T>> GetAllAsync();
    
    /// <summary>
    /// Находит сущности по указанному предикату.
    /// </summary>
    /// <param name="predicate">Предикат для фильтрации сущностей.</param>
    /// <returns>Коллекция найденных сущностей.</returns>
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    
    /// <summary>
    /// Добавляет новую сущность в репозиторий.
    /// </summary>
    /// <param name="entity">Добавляемая сущность.</param>
    Task AddAsync(T entity);
    
    /// <summary>
    /// Обновляет существующую сущность в репозитории.
    /// </summary>
    /// <param name="entity">Обновляемая сущность.</param>
    Task UpdateAsync(T entity);
    
    /// <summary>
    /// Удаляет сущность по уникальному идентификатору.
    /// </summary>
    /// <param name="id">Уникальный идентификатор удаляемой сущности.</param>
    Task DeleteAsync(Guid id);
    
    /// <summary>
    /// Сохраняет все изменения в репозитории.
    /// </summary>
    /// <returns>Количество затронутых строк.</returns>
    Task<int> SaveChangesAsync();
}