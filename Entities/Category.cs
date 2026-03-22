// Категория товара: идентификатор и название. Справочник для каталога.
// ООП: простой класс-сущность (oop/01_Classes_And_Objects).

namespace CollectionsOopExample.Entities;

public class Category
{
    public Category(string id, string name)
    {
        Id = id;
        Name = name;
    }

    /// <summary>
    /// Уникальный идентификатор категории.
    /// </summary>
    public string Id { get; }

    /// <summary>
    /// Название категории.
    /// </summary>
    public string Name { get; set; } = "";
}
