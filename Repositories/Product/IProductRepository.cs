// Абстракция доступа к товарам. D-SOLID.

namespace CollectionsOopExample.Repositories;

using CollectionsOopExample.Entities;

public interface IProductRepository
{
    void Add(Product product);
    Product? GetById(int id);
    IReadOnlyList<Product> GetAll();
}
