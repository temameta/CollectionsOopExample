// Транзакция расхода: дата, сумма, категория, описание.
// ООП: класс с данными (oop/01_Classes_And_Objects).

namespace CollectionsOopExample.Entities;

public class Transaction
{
    public Transaction(DateTime date, decimal amount, string categoryId, string description = "")
    {
        Date = date;
        Amount = amount;
        CategoryId = categoryId;
        Description = description;
    }

    /// <summary>
    /// Дата транзакции.
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Сумма расхода.
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Идентификатор категории расхода.
    /// </summary>
    public string CategoryId { get; set; } = "";

    /// <summary>
    /// Описание транзакции.
    /// </summary>
    public string Description { get; set; } = "";
}
