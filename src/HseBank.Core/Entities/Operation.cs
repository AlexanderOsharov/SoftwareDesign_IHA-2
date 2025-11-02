using System;
using HseBank.Core.Enums;
using HseBank.Core.Exceptions;

namespace HseBank.Core.Entities;

/// <summary>
/// Сущность финансовой операции (доход или расход).
/// </summary>
public class Operation
{
    /// <summary>
    /// Уникальный идентификатор операции.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Тип операции (доход или расход).
    /// </summary>
    public OperationType Type { get; private set; }

    /// <summary>
    /// Идентификатор счета, к которому относится операция.
    /// </summary>
    public Guid BankAccountId { get; private set; }

    /// <summary>
    /// Сумма операции.
    /// </summary>
    public decimal Amount { get; private set; }

    /// <summary>
    /// Дата операции.
    /// </summary>
    public DateTime Date { get; private set; }

    /// <summary>
    /// Описание операции (опционально).
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Идентификатор категории, к которой относится операция (опционально).
    /// </summary>
    public Guid? CategoryId { get; private set; }

    /// <summary>
    /// Приватный конструктор для создания операции через фабричный метод.
    /// </summary>
    private Operation() { }

    /// <summary>
    /// Создает новую финансовую операцию с указанными параметрами.
    /// </summary>
    /// <param name="type">Тип операции (доход/расход).</param>
    /// <param name="bankAccountId">Идентификатор счета.</param>
    /// <param name="amount">Сумма операции. Должна быть положительной.</param>
    /// <param name="date">Дата операции.</param>
    /// <param name="description">Описание операции (опционально).</param>
    /// <param name="categoryId">Идентификатор категории (опционально).</param>
    /// <returns>Новый экземпляр финансовой операции.</returns>
    /// <exception cref="DomainException">Выбрасывается если сумма операции не
    /// положительная.</exception>
    public static Operation Create(OperationType type, Guid bankAccountId, decimal amount,
                                   DateTime date, string? description = null,
                                   Guid? categoryId = null)
    {
        if (amount <= 0)
            throw new DomainException("Сумма операции должна быть положительной");

        return new Operation
        {
            Id = Guid.NewGuid(),
            Type = type,
            BankAccountId = bankAccountId,
            Amount = amount,
            Date = date,
            Description = description?.Trim(),
            CategoryId = categoryId
        };
    }

    /// <summary>
    /// Создает операцию с указанным ID (для импорта).
    /// </summary>
    /// <param name="id">ID операции.</param>
    /// <param name="type">Тип операции.</param>
    /// <param name="bankAccountId">ID счета.</param>
    /// <param name="amount">Сумма операции.</param>
    /// <param name="date">Дата операции.</param>
    /// <param name="description">Описание операции.</param>
    /// <param name="categoryId">ID категории.</param>
    /// <returns>Экземпляр операции.</returns>
    public static Operation CreateWithId(Guid id, OperationType type, Guid bankAccountId,
                                         decimal amount, DateTime date, string? description = null,
                                         Guid? categoryId = null)
    {
        if (amount <= 0)
            throw new DomainException("Сумма операции должна быть положительной");

        return new Operation
        {
            Id = id,
            Type = type,
            BankAccountId = bankAccountId,
            Amount = amount,
            Date = date,
            Description = description?.Trim(),
            CategoryId = categoryId
        };
    }

    /// <summary>
    /// Обновляет параметры существующей финансовой операции.
    /// </summary>
    /// <param name="type">Новый тип операции.</param>
    /// <param name="bankAccountId">Новый идентификатор счета.</param>
    /// <param name="amount">Новая сумма операции. Должна быть положительной.</param>
    /// <param name="date">Новая дата операции.</param>
    /// <param name="description">Новое описание операции (опционально).</param>
    /// <param name="categoryId">Новый идентификатор категории (опционально).</param>
    /// <exception cref="DomainException">Выбрасывается если новая сумма операции не
    /// положительная.</exception>
    public void Update(OperationType type, Guid bankAccountId, decimal amount, DateTime date,
                       string? description = null, Guid? categoryId = null)
    {
        if (amount <= 0)
            throw new DomainException("Сумма операции должна быть положительной");

        Type = type;
        BankAccountId = bankAccountId;
        Amount = amount;
        Date = date;
        Description = description?.Trim();
        CategoryId = categoryId;
    }
}
