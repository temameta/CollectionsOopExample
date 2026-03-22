// Абстракция доступа к категориям товаров. D-SOLID.

namespace CollectionsOopExample.Repositories;

using CollectionsOopExample.Entities;

public interface ICategoryRepository
{
    void Add(Category category);
    Category? GetById(string id);
    IReadOnlyList<Category> GetAll();
}
