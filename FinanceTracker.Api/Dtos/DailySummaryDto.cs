namespace FinanceTracker.Api.Dtos
{
    public class DailySummaryDto
    {
        public DateOnly Date {  get; set; }
        public decimal Total { get; set; }
        public string Sticker { get; set; } = null!;
    }
}
