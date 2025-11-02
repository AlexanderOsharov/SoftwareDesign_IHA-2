using System;
using HseBank.Core.Exceptions;

namespace HseBank.Core.Entities;

/// <summary>
/// Сущность банковского счета для учета финансов.
/// </summary>
public class BankAccount
{
    /// <summary>
    /// Уникальный идентификатор счета.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Название счета (например, "Основной счет").
    /// </summary>
    public string Name { get; private set; } = null!;

    /// <summary>
    /// Текущий баланс счета.
    /// </summary>
    public decimal Balance { get; private set; }

    /// <summary>
    /// Начальный баланс счета (не изменяется после создания).
    /// </summary>
    public decimal InitialBalance { get; private set; }

    /// <summary>
    /// Приватный конструктор для создания счета через фабричный метод.
    /// </summary>
    private BankAccount()
    {
        Name = string.Empty;
    }

    /// <summary>
    /// Создает новый банковский счет с указанным названием и начальным балансом.
    /// </summary>
    /// <param name="name">Название счета. Не может быть пустым.</param>
    /// <param name="initialBalance">Начальный баланс. Не может быть отрицательным.</param>
    /// <returns>Новый экземпляр банковского счета.</returns>
    /// <exception cref="DomainException">Выбрасывается если название пустое или начальный баланс
    /// отрицательный.</exception>
    public static BankAccount Create(string name, decimal initialBalance = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Название счета не может быть пустым");

        if (initialBalance < 0)
            throw new DomainException("Начальный баланс не может быть отрицательным");

        return new BankAccount
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Balance = initialBalance,
            InitialBalance = initialBalance
        };
    }

    /// <summary>
    /// Создает банковский счет с указанным ID (для импорта).
    /// </summary>
    /// <param name="id">ID счета.</param>
    /// <param name="name">Название счета.</param>
    /// <param name="initialBalance">Начальный баланс.</param>
    /// <returns>Экземпляр банковского счета.</returns>
    public static BankAccount CreateWithId(Guid id, string name, decimal initialBalance = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Название счета не может быть пустым");

        if (initialBalance < 0)
            throw new DomainException("Начальный баланс не может быть отрицательным");

        return new BankAccount
        {
            Id = id,
            Name = name.Trim(),
            Balance = initialBalance,
            InitialBalance = initialBalance
        };
    }

    /// <summary>
    /// Обновляет название счета.
    /// </summary>
    /// <param name="newName">Новое название счета. Не может быть пустым.</param>
    /// <exception cref="DomainException">Выбрасывается если новое название пустое.</exception>
    public void UpdateName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new DomainException("Название счета не может быть пустым");

        Name = newName.Trim();
    }

    /// <summary>
    /// Добавляет указанную сумму к текущему балансу счета.
    /// </summary>
    /// <param name="amount">Сумма для добавления. Не может быть отрицательной.</param>
    /// <exception cref="DomainException">Выбрасывается если сумма отрицательная.</exception>
    public void AddToBalance(decimal amount)
    {
        if (amount < 0)
            throw new DomainException("Невозможно добавить отрицательную сумму к балансу");

        Balance += amount;
    }

    /// <summary>
    /// Вычитает указанную сумму из текущего баланса счета.
    /// </summary>
    /// <param name="amount">Сумма для вычитания. Не может быть отрицательной.</param>
    /// <exception cref="DomainException">Выбрасывается если сумма отрицательная или недостаточно
    /// средств на счете.</exception>
    public void SubtractFromBalance(decimal amount)
    {
        if (amount < 0)
            throw new DomainException("Невозможно вычесть отрицательную сумму из баланса");

        if (Balance < amount)
            throw new DomainException("Недостаточно средств на счете");

        Balance -= amount;
    }

    /// <summary>
    /// Устанавливает полный баланс с учетом начального баланса и операций.
    /// </summary>
    /// <param name="newBalance">Новое значение баланса.</param>
    public void SetBalance(decimal newBalance)
    {
        Balance = newBalance;
    }
}
