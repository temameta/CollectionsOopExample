// Сервис заказов: простая логика + запросы через LINQ. Зависит только от интерфейсов репозиториев (D-SOLID).
// LINQ: collection/06_LINQ_Basics (Where, Select), collection/08_LINQ_Grouping_And_Aggregation (GroupBy, Sum).
// Один класс — одна ответственность: oop/07_SOLID_Single_Responsibility.

namespace CollectionsOopExample.Services;

using CollectionsOopExample.Dto;
using CollectionsOopExample.Entities;
using CollectionsOopExample.Repositories;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepo;
    private readonly ICustomerRepository _customerRepo;

    public OrderService(IOrderRepository orderRepo, ICustomerRepository customerRepo)
    {
        _orderRepo = orderRepo;
        _customerRepo = customerRepo;
    }

    public void AddCustomer(int id, string name, string email)
    {
        _customerRepo.Add(new Customer(id, name, email));
    }

    public Order CreateOrder(int customerId)
    {
        var id = _orderRepo.GetNextId();
        var order = new Order(id, customerId);
        _orderRepo.Add(order);
        return order;
    }

    public void AddItemToOrder(int orderId, string productName, int quantity, decimal unitPrice)
    {
        var order = _orderRepo.GetById(orderId);
        order?.AddItem(productName, quantity, unitPrice);
    }

    public void SetOrderStatus(int orderId, OrderStatus status)
    {
        var order = _orderRepo.GetById(orderId);
        if (order != null) order.Status = status;
    }

    public Order? GetOrderById(int id) => _orderRepo.GetById(id);

    // Запрос: фильтр по статусу (collection/06_LINQ_Basics — Where).
    public IReadOnlyList<Order> GetOrdersByStatus(OrderStatus status)
    {
        return _orderRepo.GetAll()
            .Where(o => o.Status == status)
            .ToList();
    }

    // Запрос: сумма выручки по статусу (Where + Sum, collection/08 — агрегация).
    public decimal GetRevenueByStatus(OrderStatus status)
    {
        return _orderRepo.GetAll()
            .Where(o => o.Status == status)
            .Sum(o => o.Total);
    }

    // Запрос: группировка по клиенту, сумма по каждому (collection/08 — GroupBy, Sum). Возврат без кортежа.
    public IEnumerable<CustomerTotalResult> GetTotalsByCustomer()
    {
        var customers = _customerRepo.GetAll();
        return _orderRepo.GetAll()
            .GroupBy(o => o.CustomerId)
            .Select(g =>
            {
                var name = customers.FirstOrDefault(c => c.Id == g.Key)?.Name ?? "?";
                return new CustomerTotalResult { CustomerName = name, Total = g.Sum(o => o.Total) };
            });
    }
}
