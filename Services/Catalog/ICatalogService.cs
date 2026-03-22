// Абстракция сервиса каталога. Консоль зависит от интерфейса (D-SOLID).

namespace CollectionsOopExample.Services;

using CollectionsOopExample.Dto;
using CollectionsOopExample.Entities;

public interface ICatalogService
{
    void AddCategory(string id, string name);
    void AddProduct(int id, string sku, string name, string categoryId, decimal price, int stock = 0);
    IReadOnlyList<Product> SearchByName(string part);
    IReadOnlyList<Product> GetTopByPrice(int count);
    IEnumerable<CategoryStatResult> GetStatsByCategory();
}
