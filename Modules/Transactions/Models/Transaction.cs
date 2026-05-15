namespace ExpensesApi.Modules.Transactions.Models
{

    public class Transaction(int Id, TransactionType Type, string Name, int Amount, DateTime CreatedAt)
    {
        public int Id { get; set; } = Id;
        public TransactionType Type { get; set; } = Type;
        public string Name { get; set; } = Name;
        public int Amount { get; set; } = Amount;
        public DateTime CreatedAt { get; set; } = CreatedAt;
    }
}