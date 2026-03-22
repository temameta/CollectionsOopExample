// Сервис расходов: логика + LINQ. Зависит от ITransactionRepository, IExpenseCategoryRepository (D-SOLID).
// LINQ: Where по дате (collection/06), GroupBy, Sum (collection/08), OrderByDescending, Take (collection/07).

namespace CollectionsOopExample.Services;

using CollectionsOopExample.Dto;
using CollectionsOopExample.Entities;
using CollectionsOopExample.Repositories;

public class ExpenseService : IExpenseService
{
    private readonly ITransactionRepository _transactionRepo;
    private readonly IExpenseCategoryRepository _categoryRepo;

    public ExpenseService(ITransactionRepository transactionRepo, IExpenseCategoryRepository categoryRepo)
    {
        _transactionRepo = transactionRepo;
        _categoryRepo = categoryRepo;
    }

    public void AddCategory(string id, string name)
    {
        _categoryRepo.Add(new ExpenseCategory(id, name));
    }

    public void AddTransaction(DateTime date, decimal amount, string categoryId, string description = "")
    {
        _transactionRepo.Add(new Transaction(date, amount, categoryId, description));
    }

    // Запрос: общая сумма за период (Where + Sum — collection/06, 08).
    public decimal GetTotal(DateTime? from = null, DateTime? to = null)
    {
        var q = _transactionRepo.GetAll().AsEnumerable();
        if (from.HasValue) q = q.Where(t => t.Date >= from.Value);
        if (to.HasValue) q = q.Where(t => t.Date <= to.Value);
        return q.Sum(t => t.Amount);
    }

    // Запрос: суммы по категориям за период (GroupBy + Sum — collection/08). Возврат без кортежа.
    public IReadOnlyList<ExpenseByCategoryResult> GetByCategory(DateTime? from = null, DateTime? to = null)
    {
        var q = _transactionRepo.GetAll().AsEnumerable();
        if (from.HasValue) q = q.Where(t => t.Date >= from.Value);
        if (to.HasValue) q = q.Where(t => t.Date <= to.Value);
        var categories = _categoryRepo.GetAll().ToDictionary(c => c.Id, c => c.Name);
        return q
            .GroupBy(t => t.CategoryId)
            .Select(g =>
            {
                var name = categories.TryGetValue(g.Key, out var n) ? n : g.Key;
                return new ExpenseByCategoryResult { CategoryName = name, Amount = g.Sum(t => t.Amount) };
            })
            .OrderByDescending(x => x.Amount)
            .ToList();
    }

    // Запрос: последние N транзакций (OrderByDescending + Take — collection/07).
    public IReadOnlyList<Transaction> GetRecent(int count)
    {
        return _transactionRepo.GetAll()
            .OrderByDescending(t => t.Date)
            .Take(count)
            .ToList();
    }
}
