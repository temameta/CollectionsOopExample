// Категория расхода для учёта транзакций. Справочник.
// ООП: простой класс-сущность (oop/01_Classes_And_Objects).

namespace CollectionsOopExample.Entities;

public class ExpenseCategory
{
    public ExpenseCategory(string id, string name)
    {
        Id = id;
        Name = name;
    }

    /// <summary>
    /// Уникальный идентификатор категории расхода.
    /// </summary>
    public string Id { get; }

    /// <summary>
    /// Название категории.
    /// </summary>
    public string Name { get; set; } = "";
}
