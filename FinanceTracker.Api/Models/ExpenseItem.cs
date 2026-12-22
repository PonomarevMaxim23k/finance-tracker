namespace FinanceTracker.Api.Models
{
    public class ExpenseItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public bool IsActive { get; set; } = true;
        public List<Transaction> Transactions { get; set; } = new();
    }
}
