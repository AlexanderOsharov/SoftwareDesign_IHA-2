using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HseBank.Core.Entities;
using HseBank.Core.Enums;
using HseBank.Core.Interfaces;

namespace HseBank.Infrastructure.Repositories;

/// <summary>
/// Репозиторий для работы с категориями финансовых операций.
/// Реализует интерфейс ICategoryRepository с использованием in-memory хранилища.
/// </summary>
public class CategoryRepository : ICategoryRepository
{
    /// <summary>
    /// Базовый in-memory репозиторий для работы с категориями.
    /// </summary>
    private readonly InMemoryRepository<Category> _repository;

    /// <summary>
    /// Создает новый экземпляр репозитория для работы с категориями.
    /// </summary>
    public CategoryRepository()
    {
        _repository = new InMemoryRepository<Category>(category => category.Id);
    }

    /// <summary>
    /// Получает категорию по уникальному идентификатору.
    /// </summary>
    /// <param name="id">Уникальный идентификатор категории.</param>
    /// <returns>Найденная категория или null, если не найдена.</returns>
    public async Task<Category?> GetByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }

    /// <summary>
    /// Получает все категории.
    /// </summary>
    /// <returns>Коллекция всех категорий.</returns>
    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    /// <summary>
    /// Находит категории по указанному предикату.
    /// </summary>
    /// <param name="predicate">Предикат для фильтрации категорий.</param>
    /// <returns>Коллекция найденных категорий.</returns>
    public async Task<IEnumerable<Category>> FindAsync(System.Linq.Expressions.Expression<Func<Category, bool>> predicate)
    {
        return await _repository.FindAsync(predicate);
    }

    /// <summary>
    /// Добавляет новую категорию в репозиторий.
    /// </summary>
    /// <param name="entity">Добавляемая категория.</param>
    public async Task AddAsync(Category entity)
    {
        await _repository.AddAsync(entity);
    }

    /// <summary>
    /// Обновляет существующую категорию в репозитории.
    /// </summary>
    /// <param name="entity">Обновляемая категория.</param>
    public async Task UpdateAsync(Category entity)
    {
        await _repository.UpdateAsync(entity);
    }

    /// <summary>
    /// Удаляет категорию по уникальному идентификатору.
    /// </summary>
    /// <param name="id">Уникальный идентификатор удаляемой категории.</param>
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
    /// Получает все категории указанного типа.
    /// </summary>
    /// <param name="type">Тип категорий (доход/расход).</param>
    /// <returns>Коллекция категорий указанного типа.</returns>
    public async Task<IEnumerable<Category>> GetByTypeAsync(CategoryType type)
    {
        var categories = await GetAllAsync();
        return categories.Where(c => c.Type == type);
    }

    /// <summary>
    /// Получает категорию по названию и типу.
    /// </summary>
    /// <param name="name">Название категории.</param>
    /// <param name="type">Тип категории.</param>
    /// <returns>Найденная категория или null, если не найдена.</returns>
    public async Task<Category?> GetByNameAndTypeAsync(string name, CategoryType type)
    {
        var categories = await GetAllAsync();
        return categories.FirstOrDefault(c => 
            c.Name.Equals(name, StringComparison.OrdinalIgnoreCase) && 
            c.Type == type);
    }
}