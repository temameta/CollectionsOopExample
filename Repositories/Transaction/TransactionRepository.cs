// Хранение транзакций. «База» — List (collection/02_List). Перебор — collection/05_IEnumerable_And_Foreach.

namespace CollectionsOopExample.Repositories;

using CollectionsOopExample.Entities;

public class TransactionRepository : ITransactionRepository
{
    /// <summary>
    /// Список транзакций в памяти.
    /// </summary>
    private readonly List<Transaction> _transactions = [];

    public void Add(Transaction transaction) => _transactions.Add(transaction);

    public IReadOnlyList<Transaction> GetAll() => _transactions;
}
