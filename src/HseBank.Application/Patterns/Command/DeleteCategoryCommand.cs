using System;
using System.Linq;
using System.Threading.Tasks;
using HseBank.Core.Interfaces;

namespace HseBank.Application.Patterns.Command;

/// <summary>
/// Команда для удаления категории финансовых операций.
/// Реализует паттерн Команда для инкапсуляции операции удаления категории.
/// </summary>
public class DeleteCategoryCommand : ICommand {
    private readonly ICategoryRepository _categoryRepository;
    private readonly IOperationRepository _operationRepository;
    private readonly Guid _categoryId;

    private Core.Entities.Category? _deletedCategory;
    private System.Collections.Generic
        .List<Core.Entities.Operation>? _relatedOperations;

    /// <summary>
    /// Создает новую команду для удаления категории.
    /// </summary>
    /// <param name="categoryRepository">Репозиторий для работы с
    /// категориями.</param> <param name="operationRepository">Репозиторий для
    /// работы с операциями.</param> <param name="categoryId">Идентификатор
    /// удаляемой категории.</param>
    public DeleteCategoryCommand(ICategoryRepository categoryRepository,
                                 IOperationRepository operationRepository,
                                 Guid categoryId) {
        _categoryRepository = categoryRepository;
        _operationRepository = operationRepository;
        _categoryId = categoryId;
    }

    /// <summary>
    /// Выполняет команду удаления категории.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию удаления
    /// категории.</returns>
    public async Task ExecuteAsync() {
        // Проверяем существование категории
        var category = await _categoryRepository.GetByIdAsync(_categoryId);
        if (category == null)
            throw new ArgumentException(
                $"Категория с ID {_categoryId} не найдена");

        // Сохраняем данные для возможной отмены
        _deletedCategory = category;

        // Проверяем, есть ли связанные операции
        var categoryOperations =
            await _operationRepository.GetByCategoryAsync(_categoryId);
        _relatedOperations = categoryOperations.ToList();

        if (_relatedOperations.Any())
            throw new InvalidOperationException(
                "Невозможно удалить категорию, так как с ней связаны финансовые операции");

        // Удаляем категорию
        await _categoryRepository.DeleteAsync(_categoryId);
        await _categoryRepository.SaveChangesAsync();
    }

    /// <summary>
    /// Отменяет удаление категории.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию отмены удаления
    /// категории.</returns>
    public async Task UndoAsync() {
        if (_deletedCategory != null) {
            // Восстанавливаем категорию
            await _categoryRepository.AddAsync(_deletedCategory);
            await _categoryRepository.SaveChangesAsync();

            // Если были связанные операции, восстанавливаем ссылки на категорию
            if (_relatedOperations != null && _relatedOperations.Any()) {
                foreach (var operation in _relatedOperations) {
                    // В реальной реализации здесь нужно обновить операции с
                    // новой категорией Но так как операции были проверены на
                    // отсутствие, этот код не выполнится
                }
            }
        }
    }
}
