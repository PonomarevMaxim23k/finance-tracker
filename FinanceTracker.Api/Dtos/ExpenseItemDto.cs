using FinanceTracker.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.Api.Dtos
{
    public class ExpenseItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public bool IsActive { get; set; } = true;
    }
    public class ExpenseItemUpsertDto
    {
        [Required(ErrorMessage = "Название обязательно")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Название должно содержать от 3 до 100 символов")]
        [RegularExpression(@"^[^\r\n]+$", ErrorMessage = "Название должно быть однострочным")]
        public string Name { get; set; } = null!;
        [Range(1, int.MaxValue, ErrorMessage = "Нужно указать категорию")]
        public int CategoryId { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
