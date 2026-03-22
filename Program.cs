// Точка входа. Сборка приложения: создаём конкретные репозитории и сервисы,
// передаём сервисы в консольное меню. Связь по D-SOLID — только через интерфейсы.
// См. oop/11_SOLID_Dependency_Inversion — «создание на краю приложения».

using CollectionsOopExample.Console;
using CollectionsOopExample.Entities;
using CollectionsOopExample.Repositories;
using CollectionsOopExample.Services;

// 1. Репозитории (слой «база данных» — коллекции в памяти).
var customerRepo = new CustomerRepository();
var orderRepo = new OrderRepository();
var categoryRepo = new CategoryRepository();
var productRepo = new ProductRepository();
var expenseCategoryRepo = new ExpenseCategoryRepository();
var transactionRepo = new TransactionRepository();

// 2. Сервисы зависят от интерфейсов репозиториев (D-SOLID).
IOrderService orderService = new OrderService(orderRepo, customerRepo);
ICatalogService catalogService = new CatalogService(productRepo, categoryRepo);
IExpenseService expenseService = new ExpenseService(transactionRepo, expenseCategoryRepo);

// 3. Заполняем тестовыми данными (через сервисы).
SeedData(orderService, catalogService, expenseService);

// 4. Консоль зависит только от интерфейсов сервисов.
var menu = new AppMenu(orderService, catalogService, expenseService);
menu.Run();

static void SeedData(IOrderService orderService, ICatalogService catalogService, IExpenseService expenseService)
{
    orderService.AddCustomer(1, "Иван", "ivan@mail.ru");
    orderService.AddCustomer(2, "Мария", "maria@mail.ru");

    var o1 = orderService.CreateOrder(1);
    orderService.AddItemToOrder(o1.Id, "Ноутбук", 1, 75000m);
    orderService.AddItemToOrder(o1.Id, "Мышь", 2, 800m);
    orderService.SetOrderStatus(o1.Id, OrderStatus.Submitted);

    var o2 = orderService.CreateOrder(1);
    orderService.AddItemToOrder(o2.Id, "Клавиатура", 1, 3500m);
    orderService.SetOrderStatus(o2.Id, OrderStatus.Delivered);

    var o3 = orderService.CreateOrder(2);
    orderService.AddItemToOrder(o3.Id, "Монитор", 1, 22000m);
    orderService.SetOrderStatus(o3.Id, OrderStatus.Shipped);

    catalogService.AddCategory("elec", "Электроника");
    catalogService.AddCategory("food", "Еда");
    catalogService.AddProduct(1, "NB-001", "Ноутбук", "elec", 75000m, 5);
    catalogService.AddProduct(2, "MB-002", "Мышь", "elec", 800m, 20);
    catalogService.AddProduct(3, "BR-001", "Хлеб", "food", 50m, 100);
    catalogService.AddProduct(4, "ML-001", "Молоко", "food", 80m, 50);

    expenseService.AddCategory("food", "Еда");
    expenseService.AddCategory("transport", "Транспорт");
    expenseService.AddCategory("home", "Дом");
    var baseDate = new DateTime(2025, 2, 1);
    expenseService.AddTransaction(baseDate.AddDays(0), 500m, "food", "Продукты");
    expenseService.AddTransaction(baseDate.AddDays(1), 200m, "transport", "Такси");
    expenseService.AddTransaction(baseDate.AddDays(2), 1200m, "home", "Коммуналка");
    expenseService.AddTransaction(baseDate.AddDays(3), 350m, "food", "Обед");
}
