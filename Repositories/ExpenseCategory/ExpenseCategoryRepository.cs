// Хранение категорий расходов. «База» — Dictionary (collection/03_Dictionary).

namespace CollectionsOopExample.Repositories;

using CollectionsOopExample.Entities;

public class ExpenseCategoryRepository : IExpenseCategoryRepository
{
    /// <summary>
    /// Словарь категорий расходов по id.
    /// </summary>
    private readonly Dictionary<string, ExpenseCategory> _categories = [];

    public void Add(ExpenseCategory category) => _categories[category.Id] = category;

    public ExpenseCategory? GetById(string id) => _categories.TryGetValue(id, out var c) ? c : null;

    public IReadOnlyList<ExpenseCategory> GetAll() => _categories.Values.ToList();
}
