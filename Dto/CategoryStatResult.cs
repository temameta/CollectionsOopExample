// Результат запроса «статистика по категории товаров». Вместо кортежа.

namespace CollectionsOopExample.Dto;

public class CategoryStatResult
{
    /// <summary>
    /// Название категории.
    /// </summary>
    public string CategoryName { get; set; } = "";

    /// <summary>
    /// Количество товаров в категории.
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// Суммарная стоимость остатков (цена × остаток) по категории.
    /// </summary>
    public decimal TotalValue { get; set; }
}
