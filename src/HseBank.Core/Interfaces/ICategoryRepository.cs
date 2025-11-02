using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HseBank.Core.Entities;
using HseBank.Core.Enums;

namespace HseBank.Core.Interfaces;

/// <summary>
/// Интерфейс репозитория для работы с категориями финансовых операций.
/// </summary>
public interface ICategoryRepository : IRepository<Category>
{
    /// <summary>
    /// Получает все категории указанного типа.
    /// </summary>
    /// <param name="type">Тип категорий (доход/расход).</param>
    /// <returns>Коллекция категорий указанного типа.</returns>
    Task<IEnumerable<Category>> GetByTypeAsync(CategoryType type);

    /// <summary>
    /// Получает категорию по названию и типу.
    /// </summary>
    /// <param name="name">Название категории.</param>
    /// <param name="type">Тип категории.</param>
    /// <returns>Найденная категория или null, если не найдена.</returns>
    Task<Category?> GetByNameAndTypeAsync(string name, CategoryType type);
}
