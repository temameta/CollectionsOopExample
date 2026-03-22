// Позиция заказа: товар, количество, цена. Сумма — вычисляемое свойство (не храним дубликат).
// ООП: класс с автосвойствами (oop/02_Encapsulation).

namespace CollectionsOopExample.Entities;

public class OrderItem
{
    /// <summary>
    /// Название товара в позиции.
    /// </summary>
    public string ProductName { get; set; } = "";

    /// <summary>
    /// Количество единиц.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Цена за единицу.
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Сумма по позиции (количество × цена).
    /// </summary>
    public decimal Total => Quantity * UnitPrice;
}
