// Хранение клиентов в памяти. «База данных» — один List (collection/02_List).
// Видимость данных: коллекция объявлена явно в классе.

namespace CollectionsOopExample.Repositories;

using CollectionsOopExample.Entities;

public class CustomerRepository : ICustomerRepository
{
    /// <summary>
    /// База данных: список клиентов (collection/02_List — динамический список).
    /// </summary>
    private readonly List<Customer> _customers = [];

    public void Add(Customer customer) => _customers.Add(customer);

    public Customer? GetById(int id) => _customers.FirstOrDefault(c => c.Id == id);

    public IReadOnlyList<Customer> GetAll() => _customers;
}
