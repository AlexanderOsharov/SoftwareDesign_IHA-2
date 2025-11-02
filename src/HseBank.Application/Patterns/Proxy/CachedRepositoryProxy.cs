using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using HseBank.Core.Interfaces;

namespace HseBank.Application.Patterns.Proxy;

/// <summary>
/// Прокси-репозиторий с кэшированием для улучшения производительности.
/// Реализует паттерн Прокси для добавления кэширования без изменения исходного репозитория.
/// </summary>
/// <typeparam name="T">Тип сущности.</typeparam>
public class CachedRepositoryProxy<T> : IRepository<T> where T : class
{
    private readonly IRepository<T> _repository;
    private readonly Dictionary<Guid, T> _cache = new();
    private bool _isAllLoaded = false;
    private IEnumerable<T> _allCache = Enumerable.Empty<T>();

    /// <summary>
    /// Создает новый экземпляр прокси-репозитория с кэшированием.
    /// </summary>
    /// <param name="repository">Базовый репозиторий.</param>
    public CachedRepositoryProxy(IRepository<T> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// Получает сущность по уникальному идентификатору с использованием кэша.
    /// </summary>
    /// <param name="id">Уникальный идентификатор сущности.</param>
    /// <returns>Найденная сущность или null, если не найдена.</returns>
    public async Task<T?> GetByIdAsync(Guid id)
    {
        if (_cache.TryGetValue(id, out var cachedEntity))
            return cachedEntity;

        var entity = await _repository.GetByIdAsync(id);
        if (entity != null)
            _cache[id] = entity;

        return entity;
    }

    /// <summary>
    /// Получает все сущности с использованием кэша.
    /// </summary>
    /// <returns>Коллекция всех сущностей.</returns>
    public async Task<IEnumerable<T>> GetAllAsync()
    {
        if (_isAllLoaded)
            return _allCache;

        var entities = await _repository.GetAllAsync();
        _allCache = entities;
        _isAllLoaded = true;

        // Обновляем кэш по идентификаторам
        foreach (var entity in entities)
        {
            var id = GetEntityId(entity);
            _cache[id] = entity;
        }

        return entities;
    }

    /// <summary>
    /// Находит сущности по указанному предикату с использованием кэша.
    /// </summary>
    /// <param name="predicate">Предикат для фильтрации сущностей.</param>
    /// <returns>Коллекция найденных сущностей.</returns>
    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
    {
        // Если все данные уже загружены в кэш, ищем в кэше
        if (_isAllLoaded)
            return _allCache.Where(predicate.Compile());

        // Иначе используем базовый репозиторий
        return await _repository.FindAsync(predicate);
    }

    /// <summary>
    /// Добавляет новую сущность в репозиторий и обновляет кэш.
    /// </summary>
    /// <param name="entity">Добавляемая сущность.</param>
    public async Task AddAsync(T entity)
    {
        await _repository.AddAsync(entity);
        
        var id = GetEntityId(entity);
        _cache[id] = entity;
        _isAllLoaded = false; // Сбрасываем флаг полной загрузки
    }

    /// <summary>
    /// Обновляет существующую сущность в репозитории и обновляет кэш.
    /// </summary>
    /// <param name="entity">Обновляемая сущность.</param>
    public async Task UpdateAsync(T entity)
    {
        await _repository.UpdateAsync(entity);
        
        var id = GetEntityId(entity);
        _cache[id] = entity;
        _isAllLoaded = false; // Сбрасываем флаг полной загрузки
    }

    /// <summary>
    /// Удаляет сущность по уникальному идентификатору и обновляет кэш.
    /// </summary>
    /// <param name="id">Уникальный идентификатор удаляемой сущности.</param>
    public async Task DeleteAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
        
        _cache.Remove(id);
        _isAllLoaded = false; // Сбрасываем флаг полной загрузки
    }

    /// <summary>
    /// Сохраняет все изменения в репозитории.
    /// </summary>
    /// <returns>Количество затронутых строк.</returns>
    public async Task<int> SaveChangesAsync()
    {
        return await _repository.SaveChangesAsync();
    }

    /// <summary>
    /// Получает идентификатор сущности с помощью рефлексии.
    /// </summary>
    /// <param name="entity">Сущность.</param>
    /// <returns>Идентификатор сущности.</returns>
    private Guid GetEntityId(T entity)
    {
        var idProperty = typeof(T).GetProperty("Id");
        if (idProperty == null)
            throw new InvalidOperationException($"Сущность {typeof(T).Name} не имеет свойства Id");

        return (Guid)idProperty.GetValue(entity)!;
    }

    /// <summary>
    /// Очищает кэш.
    /// </summary>
    public void ClearCache()
    {
        _cache.Clear();
        _isAllLoaded = false;
        _allCache = Enumerable.Empty<T>();
    }
}