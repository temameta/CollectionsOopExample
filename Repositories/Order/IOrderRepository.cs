// Абстракция доступа к заказам. D-SOLID: сервис зависит от этого интерфейса.

namespace CollectionsOopExample.Repositories;

using CollectionsOopExample.Entities;

public interface IOrderRepository
{
    void Add(Order order);
    int GetNextId();
    Order? GetById(int id);
    IReadOnlyList<Order> GetAll();
}
