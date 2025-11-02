using System;
using HseBank.Core.Enums;
using HseBank.Core.Exceptions;

namespace HseBank.Core.Entities;

/// <summary>
/// Сущность категории для классификации финансовых операций.
/// </summary>
public class Category
{
    /// <summary>
    /// Уникальный идентификатор категории.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Тип категории (доход или расход).
    /// </summary>
    public CategoryType Type { get; private set; }

    /// <summary>
    /// Название категории (например, "Зарплата", "Продукты").
    /// </summary>
    public string Name { get; private set; } = null!;

    /// <summary>
    /// Приватный конструктор для создания категории через фабричный метод.
    /// </summary>
    private Category()
    {
        Name = string.Empty;
    }

    /// <summary>
    /// Создает новую категорию с указанным типом и названием.
    /// </summary>
    /// <param name="type">Тип категории (доход/расход).</param>
    /// <param name="name">Название категории. Не может быть пустым.</param>
    /// <returns>Новый экземпляр категории.</returns>
    /// <exception cref="DomainException">Выбрасывается если название категории пустое.</exception>
    public static Category Create(CategoryType type, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Название категории не может быть пустым");

        return new Category { Id = Guid.NewGuid(), Type = type, Name = name.Trim() };
    }

    /// <summary>
    /// Создает категорию с указанным ID (для импорта).
    /// </summary>
    /// <param name="id">ID категории.</param>
    /// <param name="type">Тип категории.</param>
    /// <param name="name">Название категории.</param>
    /// <returns>Экземпляр категории.</returns>
    public static Category CreateWithId(Guid id, CategoryType type, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Название категории не может быть пустым");

        return new Category { Id = id, Type = type, Name = name.Trim() };
    }

    /// <summary>
    /// Обновляет тип и название категории.
    /// </summary>
    /// <param name="type">Новый тип категории.</param>
    /// <param name="name">Новое название категории. Не может быть пустым.</param>
    /// <exception cref="DomainException">Выбрасывается если новое название категории
    /// пустое.</exception>
    public void Update(CategoryType type, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Название категории не может быть пустым");

        Type = type;
        Name = name.Trim();
    }
}
