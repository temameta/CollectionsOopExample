// Абстракция доступа к категориям расходов. D-SOLID.

namespace CollectionsOopExample.Repositories;

using CollectionsOopExample.Entities;

public interface IExpenseCategoryRepository
{
    void Add(ExpenseCategory category);
    ExpenseCategory? GetById(string id);
    IReadOnlyList<ExpenseCategory> GetAll();
}
