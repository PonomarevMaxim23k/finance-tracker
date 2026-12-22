using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.Api.Dtos
{
    public class CategoryDto
    { 
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal MonthlyBudget { get; set; }
        public bool IsActive { get; set; }
    }
    public class CategoryUpsertDto
    {
        [Required(ErrorMessage = "Название обязательно")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Название должно содержать от 3 до 100 символов")]
        [RegularExpression(@"^[^\r\n]+$", ErrorMessage = "Название должно быть однострочным")]
        public string Name { get; set; } = null!;
        [Range(0, 1_000_000_000, ErrorMessage = "Бюджет должен быть неотрицательным числом")]
        public decimal MonthlyBudget { get; set; }
        public bool IsActive { get; set; } = true;

    }
}
