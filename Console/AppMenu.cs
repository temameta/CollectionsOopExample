// Консольный слой: бесконечное меню. Зависит только от интерфейсов сервисов (D-SOLID).
// Не создаёт сервисы и репозитории — получает их извне (oop/11_SOLID_Dependency_Inversion).
// Результаты сервисов выводим через свойства DTO, без кортежей.

namespace CollectionsOopExample.Console;

using CollectionsOopExample.Entities;
using CollectionsOopExample.Services;

public class AppMenu
{
    private readonly IOrderService _orderService;
    private readonly ICatalogService _catalogService;
    private readonly IExpenseService _expenseService;

    public AppMenu(IOrderService orderService, ICatalogService catalogService, IExpenseService expenseService)
    {
        _orderService = orderService;
        _catalogService = catalogService;
        _expenseService = expenseService;
    }

    /// <summary>
    /// Бесконечный цикл меню: показ пунктов, ввод выбора, выполнение, снова меню.
    /// </summary>
    public void Run()
    {
        while (true)
        {
            PrintMenu();
            var key = System.Console.ReadLine()?.Trim() ?? "";

            if (key == "0") break;

            switch (key)
            {
                case "1": ShowOrdersByStatus(); break;
                case "2": ShowTotalsByCustomer(); break;
                case "3": ShowRevenueDelivered(); break;
                case "4": ShowCatalogSearch(); break;
                case "5": ShowTopByPrice(); break;
                case "6": ShowStatsByCategory(); break;
                case "7": ShowExpenseTotal(); break;
                case "8": ShowExpensesByCategory(); break;
                case "9": ShowRecentTransactions(); break;
                default:
                    System.Console.WriteLine("Неизвестный пункт.");
                    break;
            }

            System.Console.WriteLine();
        }

        System.Console.WriteLine("Выход.");
    }

    private void PrintMenu()
    {
        System.Console.WriteLine("--- Меню ---");
        System.Console.WriteLine("1 — Заказы по статусу Submitted");
        System.Console.WriteLine("2 — Суммы по клиентам");
        System.Console.WriteLine("3 — Выручка по статусу Delivered");
        System.Console.WriteLine("4 — Поиск товара по имени");
        System.Console.WriteLine("5 — Топ-2 по цене");
        System.Console.WriteLine("6 — Статистика по категориям");
        System.Console.WriteLine("7 — Общая сумма расходов");
        System.Console.WriteLine("8 — Расходы по категориям");
        System.Console.WriteLine("9 — Последние 2 транзакции");
        System.Console.WriteLine("0 — Выход");
        System.Console.Write("Выбор: ");
    }

    private void ShowOrdersByStatus()
    {
        var orders = _orderService.GetOrdersByStatus(OrderStatus.Submitted);
        System.Console.WriteLine("Заказы (Submitted):");
        foreach (var o in orders)
            System.Console.WriteLine($"  #{o.Id}  клиент {o.CustomerId}  сумма {o.Total}");
        if (orders.Count == 0) System.Console.WriteLine("  Нет заказов.");
    }

    private void ShowTotalsByCustomer()
    {
        System.Console.WriteLine("Сумма по клиентам:");
        foreach (var item in _orderService.GetTotalsByCustomer())
            System.Console.WriteLine($"  {item.CustomerName}: {item.Total}");
    }

    private void ShowRevenueDelivered()
    {
        var revenue = _orderService.GetRevenueByStatus(OrderStatus.Delivered);
        System.Console.WriteLine("Выручка (Delivered): " + revenue);
    }

    private void ShowCatalogSearch()
    {
        System.Console.Write("Введите часть имени товара: ");
        var part = System.Console.ReadLine()?.Trim() ?? "мышь";
        var list = _catalogService.SearchByName(part);
        System.Console.WriteLine("Найдено:");
        foreach (var p in list)
            System.Console.WriteLine($"  {p.Sku} {p.Name} {p.Price}");
        if (list.Count == 0) System.Console.WriteLine("  Ничего.");
    }

    private void ShowTopByPrice()
    {
        var list = _catalogService.GetTopByPrice(2);
        System.Console.WriteLine("Топ-2 по цене:");
        foreach (var p in list)
            System.Console.WriteLine($"  {p.Name} {p.Price}");
    }

    private void ShowStatsByCategory()
    {
        System.Console.WriteLine("Статистика по категориям:");
        foreach (var item in _catalogService.GetStatsByCategory())
            System.Console.WriteLine($"  {item.CategoryName}: товаров {item.Count}, суммарная стоимость остатков {item.TotalValue}");
    }

    private void ShowExpenseTotal()
    {
        var total = _expenseService.GetTotal();
        System.Console.WriteLine("Общая сумма расходов: " + total);
    }

    private void ShowExpensesByCategory()
    {
        System.Console.WriteLine("Расходы по категориям:");
        foreach (var item in _expenseService.GetByCategory())
            System.Console.WriteLine($"  {item.CategoryName}: {item.Amount}");
    }

    private void ShowRecentTransactions()
    {
        var list = _expenseService.GetRecent(2);
        System.Console.WriteLine("Последние 2 транзакции:");
        foreach (var t in list)
            System.Console.WriteLine($"  {t.Date:dd.MM.yyyy}  {t.Amount}  {t.CategoryId}  {t.Description}");
    }
}
