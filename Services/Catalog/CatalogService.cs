// Сервис каталога: логика + LINQ-запросы. Зависит от IProductRepository, ICategoryRepository (D-SOLID).
// LINQ: Where (collection/06), OrderBy/OrderByDescending, Take (collection/07), GroupBy, Sum (collection/08).

namespace CollectionsOopExample.Services;

using CollectionsOopExample.Dto;
using CollectionsOopExample.Entities;
using CollectionsOopExample.Repositories;

public class CatalogService : ICatalogService
{
    private readonly IProductRepository _productRepo;
    private readonly ICategoryRepository _categoryRepo;

    public CatalogService(IProductRepository productRepo, ICategoryRepository categoryRepo)
    {
        _productRepo = productRepo;
        _categoryRepo = categoryRepo;
    }

    public void AddCategory(string id, string name)
    {
        _categoryRepo.Add(new Category(id, name));
    }

    public void AddProduct(int id, string sku, string name, string categoryId, decimal price, int stock = 0)
    {
        _productRepo.Add(new Product(id, sku, name, categoryId, price, stock));
    }

    // Запрос: поиск по имени (Where — collection/06_LINQ_Basics).
    public IReadOnlyList<Product> SearchByName(string part)
    {
        return _productRepo.GetAll()
            .Where(p => p.Name.Contains(part, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    // Запрос: топ N по цене (OrderByDescending + Take — collection/07_LINQ_More_Operators).
    public IReadOnlyList<Product> GetTopByPrice(int count)
    {
        return _productRepo.GetAll()
            .OrderByDescending(p => p.Price)
            .Take(count)
            .ToList();
    }

    // Запрос: статистика по категориям (GroupBy, Count, Sum — collection/08). Возврат без кортежа.
    public IEnumerable<CategoryStatResult> GetStatsByCategory()
    {
        var categories = _categoryRepo.GetAll().ToDictionary(c => c.Id, c => c.Name);
        return _productRepo.GetAll()
            .GroupBy(p => p.CategoryId)
            .Select(g =>
            {
                var name = categories.TryGetValue(g.Key, out var n) ? n : g.Key;
                return new CategoryStatResult { CategoryName = name, Count = g.Count(), TotalValue = g.Sum(p => p.Price * p.Stock) };
            });
    }
}
