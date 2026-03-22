// Заказ: идентификатор, клиент, статус и список позиций.
// ООП: композиция — заказ «имеет» список позиций (oop/12_Composition_And_More).
// Коллекции: внутри — List<OrderItem> (collection/02_List); снаружи отдаём IReadOnlyList (инкапсуляция).

namespace CollectionsOopExample.Entities;

public class Order
{
    /// <summary>
    /// Внутренний список позиций — снаружи только чтение (oop/02_Encapsulation).
    /// </summary>
    private readonly List<OrderItem> _items = [];

    public Order(int id, int customerId)
    {
        Id = id;
        CustomerId = customerId;
        Status = OrderStatus.Draft;
    }

    /// <summary>
    /// Уникальный идентификатор заказа.
    /// </summary>
    public int Id { get; }

    /// <summary>
    /// Идентификатор клиента.
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Текущий статус заказа.
    /// </summary>
    public OrderStatus Status { get; set; }

    /// <summary>
    /// Позиции заказа (только чтение).
    /// </summary>
    public IReadOnlyList<OrderItem> Items => _items;

    /// <summary>
    /// Общая сумма заказа (сумма по всем позициям).
    /// </summary>
    public decimal Total => _items.Sum(i => i.Total);

    public void AddItem(string productName, int quantity, decimal unitPrice)
    {
        _items.Add(new OrderItem { ProductName = productName, Quantity = quantity, UnitPrice = unitPrice });
    }
}
