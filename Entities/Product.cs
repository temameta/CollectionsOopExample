// Товар: id, артикул, название, категория, цена, остаток.
// ООП: инкапсуляция — остаток меняется только через методы Restock (oop/02_Encapsulation).

namespace CollectionsOopExample.Entities;

public class Product
{
    /// <summary>
    /// Остаток на складе (приватное поле, снаружи только чтение).
    /// </summary>
    private int _stock;

    public Product(int id, string sku, string name, string categoryId, decimal price, int stock = 0)
    {
        Id = id;
        Sku = sku;
        Name = name;
        CategoryId = categoryId;
        Price = price;
        _stock = stock;
    }

    /// <summary>
    /// Уникальный идентификатор товара.
    /// </summary>
    public int Id { get; }

    /// <summary>
    /// Артикул (SKU).
    /// </summary>
    public string Sku { get; set; } = "";

    /// <summary>
    /// Название товара.
    /// </summary>
    public string Name { get; set; } = "";

    /// <summary>
    /// Идентификатор категории.
    /// </summary>
    public string CategoryId { get; set; } = "";

    /// <summary>
    /// Цена за единицу.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Остаток на складе (только чтение).
    /// </summary>
    public int Stock => _stock;

    public void Restock(int quantity)
    {
        if (quantity > 0) _stock += quantity;
    }
}
