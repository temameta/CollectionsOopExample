// Абстракция сервиса заказов. Консоль зависит от этого интерфейса, а не от OrderService.
// D-SOLID: oop/11_SOLID_Dependency_Inversion.

namespace CollectionsOopExample.Services;

using CollectionsOopExample.Dto;
using CollectionsOopExample.Entities;

public interface IOrderService
{
    void AddCustomer(int id, string name, string email);
    Order CreateOrder(int customerId);
    void AddItemToOrder(int orderId, string productName, int quantity, decimal unitPrice);
    void SetOrderStatus(int orderId, OrderStatus status);
    IReadOnlyList<Order> GetOrdersByStatus(OrderStatus status);
    decimal GetRevenueByStatus(OrderStatus status);
    IEnumerable<CustomerTotalResult> GetTotalsByCustomer();
    Order? GetOrderById(int id);
}
