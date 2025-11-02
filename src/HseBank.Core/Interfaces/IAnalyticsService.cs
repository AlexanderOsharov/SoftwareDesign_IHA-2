using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HseBank.Core.Entities;

namespace HseBank.Core.Interfaces;

/// <summary>
/// Интерфейс сервиса для проведения финансовой аналитики.
/// </summary>
public interface IAnalyticsService
{
    /// <summary>
    /// Рассчитывает разницу между доходами и расходами за указанный период.
    /// </summary>
    /// <param name="startDate">Начальная дата периода.</param>
    /// <param name="endDate">Конечная дата периода.</param>
    /// <returns>Разница между доходами и расходами (положительное число - профицит, отрицательное -
    /// дефицит).</returns>
    Task<decimal> GetBalanceDifferenceForPeriodAsync(DateTime startDate, DateTime endDate,
                                                     Guid? bankAccountId = null);

    /// <summary>
    /// Группирует доходы по категориям за указанный период.
    /// </summary>
    /// <param name="startDate">Начальная дата периода.</param>
    /// <param name="endDate">Конечная дата периода.</param>
    /// <returns>Словарь, где ключ - название категории, значение - сумма доходов по этой
    /// категории.</returns>
    Task<Dictionary<string, decimal>> GetIncomeByCategoryAsync(DateTime startDate, DateTime endDate,
                                                               Guid? bankAccountId = null);

    /// <summary>
    /// Группирует расходы по категориям за указанный период.
    /// </summary>
    /// <param name="startDate">Начальная дата периода.</param>
    /// <param name="endDate">Конечная дата периода.</param>
    /// <returns>Словарь, где ключ - название категории, значение - сумма расходов по этой
    /// категории.</returns>
    Task<Dictionary<string, decimal>> GetExpensesByCategoryAsync(DateTime startDate, DateTime endDate,
                                                                 Guid? bankAccountId = null);

    /// <summary>
    /// Получает текущие балансы всех счетов.
    /// </summary>
    /// <returns>Словарь, где ключ - идентификатор счета, значение - текущий баланс.</returns>
    Task<Dictionary<Guid, decimal>> GetAccountBalancesAsync();

    /// <summary>
    /// Пересчитывает балансы всех счетов на основе истории операций.
    /// </summary>
    Task RecalculateBalancesAsync();
}
