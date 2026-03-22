// Результат запроса «сумма по клиенту». Используется вместо кортежа в сервисе и консоли.

namespace CollectionsOopExample.Dto;

public class CustomerTotalResult
{
    /// <summary>
    /// Имя клиента.
    /// </summary>
    public string CustomerName { get; set; } = "";

    /// <summary>
    /// Суммарная сумма заказов клиента.
    /// </summary>
    public decimal Total { get; set; }
}
