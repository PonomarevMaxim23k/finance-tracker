namespace FinanceTracker.Api.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal MonthlyBudget { get; set; }
        public bool IsActive { get; set; }
        public List<ExpenseItem> Items { get; set; } = new();
    }
}
