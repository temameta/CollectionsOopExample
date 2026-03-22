// Перечисление статусов заказа (ООП: именованные константы вместо «магических» чисел).
// См. лекцию oop/12_Composition_And_More — раздел «Enum».

namespace CollectionsOopExample.Entities;

public enum OrderStatus
{
    /// <summary>Черновик.</summary>
    Draft = 0,

    /// <summary>Оформлен.</summary>
    Submitted = 1,

    /// <summary>Отгружен.</summary>
    Shipped = 2,

    /// <summary>Доставлен.</summary>
    Delivered = 3,

    /// <summary>Отменён.</summary>
    Cancelled = 4
}
