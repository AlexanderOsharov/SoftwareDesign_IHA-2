using System.Threading.Tasks;
using HseBank.Application.Patterns.Factory;
using HseBank.Core.Entities;
using HseBank.Core.Enums;
using HseBank.Core.Interfaces;

namespace HseBank.Application.Patterns.Command;

/// <summary>
/// Команда для создания новой категории финансовых операций.
/// Реализует паттерн Команда для инкапсуляции операции создания категории.
/// </summary>
public class CreateCategoryCommand : ICommand {
    private readonly ICategoryRepository _categoryRepository;
    private readonly DomainFactory _domainFactory;
    private readonly CategoryType _type;
    private readonly string _name;
    private Category? _createdCategory;

    /// <summary>
    /// Создает новую команду для создания категории.
    /// </summary>
    /// <param name="categoryRepository">Репозиторий для работы с
    /// категориями.</param> <param name="domainFactory">Фабрика для создания
    /// доменных объектов.</param> <param name="type">Тип категории
    /// (доход/расход).</param> <param name="name">Название категории.</param>
    public CreateCategoryCommand(ICategoryRepository categoryRepository,
                                 DomainFactory domainFactory, CategoryType type,
                                 string name) {
        _categoryRepository = categoryRepository;
        _domainFactory = domainFactory;
        _type = type;
        _name = name;
    }

    /// <summary>
    /// Выполняет команду создания категории.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию создания
    /// категории.</returns>
    public async Task ExecuteAsync() {
        _createdCategory = _domainFactory.CreateCategory(_type, _name);
        await _categoryRepository.AddAsync(_createdCategory);
        await _categoryRepository.SaveChangesAsync();
    }

    /// <summary>
    /// Отменяет команду создания категории.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию создания
    /// категории.</returns>
    public async Task UndoAsync() {
        if (_createdCategory != null) {
            await _categoryRepository.DeleteAsync(_createdCategory.Id);
            await _categoryRepository.SaveChangesAsync();
        }
    }
}
