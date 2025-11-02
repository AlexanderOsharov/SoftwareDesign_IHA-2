using HseBank.Core.Entities;
using HseBank.Core.Enums;

namespace HseBank.Application.Patterns.Factory;

/// <summary>
/// Фабрика для создания доменных объектов.
/// Реализует паттерн Фабрика для централизованного создания и валидации доменных объектов.
/// </summary>
public class DomainFactory
{
    /// <summary>
    /// Создает новый банковский счет с указанным названием и начальным балансом.
    /// </summary>
    /// <param name="name">Название счета.</param>
    /// <param name="initialBalance">Начальный баланс счета.</param>
    /// <returns>Новый экземпляр банковского счета.</returns>
    public BankAccount CreateBankAccount(string name, decimal initialBalance = 0)
    {
        return BankAccount.Create(name, initialBalance);
    }

    /// <summary>
    /// Создает новую категорию финансовых операций с указанным типом и названием.
    /// </summary>
    /// <param name="type">Тип категории (доход/расход).</param>
    /// <param name="name">Название категории.</param>
    /// <returns>Новый экземпляр категории.</returns>
    public Category CreateCategory(CategoryType type, string name)
    {
        return Category.Create(type, name);
    }

    /// <summary>
    /// Создает новую финансовую операцию с указанными параметрами.
    /// </summary>
    /// <param name="type">Тип операции (доход/расход).</param>
    /// <param name="bankAccountId">Идентификатор счета.</param>
    /// <param name="amount">Сумма операции.</param>
    /// <param name="date">Дата операции.</param>
    /// <param name="description">Описание операции (опционально).</param>
    /// <param name="categoryId">Идентификатор категории (опционально).</param>
    /// <returns>Новый экземпляр финансовой операции.</returns>
    public Operation CreateOperation(
        OperationType type,
        Guid bankAccountId,
        decimal amount,
        DateTime date,
        string? description = null,
        Guid? categoryId = null)
    {
        return Operation.Create(type, bankAccountId, amount, date, description, categoryId);
    }
}