// Хранение товаров. «База» — List (collection/02_List). При необходимости можно добавить Dictionary по id для O(1).

namespace CollectionsOopExample.Repositories;

using CollectionsOopExample.Entities;

public class ProductRepository : IProductRepository
{
    /// <summary>
    /// Список товаров в памяти.
    /// </summary>
    private readonly List<Product> _products = [];

    public void Add(Product product) => _products.Add(product);

    public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

    public IReadOnlyList<Product> GetAll() => _products;
}
