using ExpensesApi.Modules.Transactions.Models;

namespace ExpensesApi.Modules.Transactions.Dtos
{
    public record CreateTransactionDto(TransactionType Type, string Name, int Amount)
    {
        public TransactionType Type { get; set; } = Type;
        public string Name { get; set; } = Name;
        public int Amount { get; set; } = Amount;

    }
}
