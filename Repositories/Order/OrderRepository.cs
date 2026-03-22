// Хранение заказов в памяти. «База» — List<Order> (collection/02_List).

namespace CollectionsOopExample.Repositories;

using CollectionsOopExample.Entities;

public class OrderRepository : IOrderRepository
{
    /// <summary>
    /// Список заказов в памяти.
    /// </summary>
    private readonly List<Order> _orders = [];

    /// <summary>
    /// Счётчик для выдачи следующего id заказа.
    /// </summary>
    private int _nextId = 1;

    public void Add(Order order) => _orders.Add(order);

    /// <summary>
    /// Возвращает следующий свободный id (для создания нового заказа).
    /// </summary>
    public int GetNextId() => _nextId++;

    public Order? GetById(int id) => _orders.FirstOrDefault(o => o.Id == id);

    public IReadOnlyList<Order> GetAll() => _orders;
}
