// Абстракция доступа к транзакциям расходов. D-SOLID.

namespace CollectionsOopExample.Repositories;

using CollectionsOopExample.Entities;

public interface ITransactionRepository
{
    void Add(Transaction transaction);
    IReadOnlyList<Transaction> GetAll();
}
