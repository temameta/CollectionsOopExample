// Сущность «Клиент»: данные о клиенте заказа.
// ООП: класс с полями и свойствами (oop/01_Classes_And_Objects), инкапсуляция через свойства (oop/02_Encapsulation).

namespace CollectionsOopExample.Entities;

public class Customer
{
    public Customer(int id, string name, string email)
    {
        Id = id;
        Name = name;
        Email = email;
    }

    /// <summary>
    /// Уникальный идентификатор клиента.
    /// </summary>
    public int Id { get; }

    /// <summary>
    /// Имя клиента.
    /// </summary>
    public string Name { get; set; } = "";

    /// <summary>
    /// Адрес электронной почты.
    /// </summary>
    public string Email { get; set; } = "";
}
