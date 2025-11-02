using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HseBank.Core.Entities;
using HseBank.Core.Enums;

namespace HseBank.Core.Interfaces;

/// <summary>
/// Интерфейс репозитория для работы с финансовыми операциями.
/// </summary>
public interface IOperationRepository : IRepository<Operation>
{
    /// <summary>
    /// Получает все операции по идентификатору счета.
    /// </summary>
    /// <param name="accountId">Идентификатор счета.</param>
    /// <returns>Коллекция операций для указанного счета.</returns>
    Task<IEnumerable<Operation>> GetByAccountAsync(Guid accountId);
    
    /// <summary>
    /// Получает все операции по идентификатору категории.
    /// </summary>
    /// <param name="categoryId">Идентификатор категории.</param>
    /// <returns>Коллекция операций для указанной категории.</returns>
    Task<IEnumerable<Operation>> GetByCategoryAsync(Guid categoryId);
    
    /// <summary>
    /// Получает все операции за указанный период времени.
    /// </summary>
    /// <param name="startDate">Начальная дата периода.</param>
    /// <param name="endDate">Конечная дата периода.</param>
    /// <returns>Коллекция операций за указанный период.</returns>
    Task<IEnumerable<Operation>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    
    /// <summary>
    /// Получает все операции указанного типа.
    /// </summary>
    /// <param name="type">Тип операций (доход/расход).</param>
    /// <returns>Коллекция операций указанного типа.</returns>
    Task<IEnumerable<Operation>> GetByTypeAsync(OperationType type);
}