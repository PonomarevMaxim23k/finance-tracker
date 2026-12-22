using FinanceTracker.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.Api.Dtos
{
    public class TransactionDto
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public decimal Amount { get; set; }
        public string? Comment { get; set; }
        public int ExpenseItemId { get; set; }
        public string ExpenseItemName { get; set; } = null!;
    }
    public class TransactionUpsertDto
    {
        [Required(ErrorMessage = "Дата обязательна")]
        public DateOnly? Date { get; set; }
        [Range(0.01, 1_000_000, ErrorMessage = "Сумма от 0.01 до 1 000 000 рублей")]
        public decimal Amount { get; set; }
        [StringLength(200, ErrorMessage = "В комментарии не более 200 символов")]
        [RegularExpression(@"^[^\r\n]*$", ErrorMessage = "Комментарий должен быть однострочным")]
        public string? Comment { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Нужно указать статью расхода")]//!
        public int ExpenseItemId { get; set; }
    }
}
