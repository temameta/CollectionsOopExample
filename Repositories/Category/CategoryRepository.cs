// Хранение категорий. «База» — Dictionary для быстрого поиска по id (collection/03_Dictionary).

namespace CollectionsOopExample.Repositories;

using CollectionsOopExample.Entities;

public class CategoryRepository : ICategoryRepository
{
    /// <summary>
    /// Словарь: ключ — id категории, значение — объект (collection/03_Dictionary).
    /// </summary>
    private readonly Dictionary<string, Category> _categories = [];

    public void Add(Category category) => _categories[category.Id] = category;

    public Category? GetById(string id) => _categories.TryGetValue(id, out var c) ? c : null;

    public IReadOnlyList<Category> GetAll() => _categories.Values.ToList();
}
