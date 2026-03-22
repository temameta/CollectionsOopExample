// Абстракция сервиса расходов. Консоль зависит от интерфейса (D-SOLID).

namespace CollectionsOopExample.Services;

using CollectionsOopExample.Dto;
using CollectionsOopExample.Entities;

public interface IExpenseService
{
    void AddCategory(string id, string name);
    void AddTransaction(DateTime date, decimal amount, string categoryId, string description = "");
    decimal GetTotal(DateTime? from = null, DateTime? to = null);
    IReadOnlyList<ExpenseByCategoryResult> GetByCategory(DateTime? from = null, DateTime? to = null);
    IReadOnlyList<Transaction> GetRecent(int count);
}
