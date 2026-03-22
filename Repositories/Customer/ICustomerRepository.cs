// Абстракция доступа к клиентам. Сервис зависит от интерфейса, а не от конкретного репозитория.
// См. oop/11_SOLID_Dependency_Inversion — зависимость от абстракций.

namespace CollectionsOopExample.Repositories;

using CollectionsOopExample.Entities;

public interface ICustomerRepository
{
    void Add(Customer customer);
    Customer? GetById(int id);
    IReadOnlyList<Customer> GetAll();
}
