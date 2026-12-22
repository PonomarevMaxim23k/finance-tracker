using FinanceTracker.Api.Models;

namespace FinanceTracker.Api.Dtos
{
    public static class DtoMappings
    {
        public static CategoryDto ToDto(this Category c) => new()
        {
            Id = c.Id,
            Name = c.Name,
            MonthlyBudget = c.MonthlyBudget,
            IsActive = c.IsActive
        };
        public static ExpenseItemDto ToDto(this ExpenseItem i) => new()
        {
            Id = i.Id,
            Name = i.Name,
            CategoryId = i.CategoryId,
            CategoryName = i.Category?.Name ?? "",
            IsActive = i.IsActive
        };
        public static TransactionDto ToDto(this Transaction t) => new()
        {
            Id = t.Id,
            Date = t.Date,
            Amount = t.Amount,
            Comment = t.Comment,
            ExpenseItemId = t.ExpenseItemId,
            ExpenseItemName = t.ExpenseItem?.Name ?? ""
        };
    }
}
