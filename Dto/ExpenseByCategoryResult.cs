// Результат запроса «сумма расходов по категории». Вместо кортежа.

namespace CollectionsOopExample.Dto;

public class ExpenseByCategoryResult
{
    /// <summary>
    /// Название категории расхода.
    /// </summary>
    public string CategoryName { get; set; } = "";

    /// <summary>
    /// Сумма расходов по этой категории.
    /// </summary>
    public decimal Amount { get; set; }
}
