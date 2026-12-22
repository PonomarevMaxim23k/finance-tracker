using FinanceTracker.Api.Data;
using FinanceTracker.Api.Dtos;
using FinanceTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace FinanceTracker.Api.Controllers
{
    [ApiController]
    [Route("api/transactions")]
    [Produces("application/json")]
    public class TransactionsController : ControllerBase
    {
        private const decimal DailyLimit = 1_000_000m;

        private readonly AppDbContext _db;

        public TransactionsController(AppDbContext db) => _db = db;

        /// <summary>Список транзакций: за всё время, за день (?date=yyyy-MM-dd) или за месяц (?year=2026 и ?month=12)</summary>
        /// <remarks>Без параметров — все транзакции. Дата и месяц взаимоисключающие.</remarks>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<TransactionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<TransactionDto>>> GetAll(
            [FromQuery] string? date, [FromQuery] int? year, [FromQuery] int? month)
        {
            IQueryable<Transaction> query = _db.Transactions.AsNoTracking().Include(t => t.ExpenseItem);

            if (date is not null)
            {
                if (year.HasValue || month.HasValue)
                    return BadRequest(new { message = "Используйте либо ?date=, либо ?year= и ?month= — не одновременно" });

                if (!TryParseDate(date, out var day))
                    return BadRequest(new { message = "Неверный формат даты. Ожидается yyyy-MM-dd, например 2026-12-20" });

                query = query.Where(t => t.Date == day);
            }
            else if (year.HasValue || month.HasValue)
            {
                if (!year.HasValue || !month.HasValue)
                    return BadRequest(new { message = "Для фильтра по месяцу нужны оба параметра: year и month" });

                if (year is < 1 or > 9999 || month is < 1 or > 12)
                    return BadRequest(new { message = "Некорректные значения: year 1–9999, month 1–12" });

                var from = new DateOnly(year.Value, month.Value, 1);
                var to = from.AddMonths(1).AddDays(-1);
                query = query.Where(t => t.Date >= from && t.Date <= to);
            }

            var transactions = await query
                .OrderByDescending(t => t.Date).ThenByDescending(t => t.Id)
                .ToListAsync();

            return Ok(transactions.Select(t => t.ToDto()));
        }
        /// <summary>Получить транзакцию по Id</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(TransactionDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TransactionDto>> GetById(int id)
        {
            var transaction = await _db.Transactions.AsNoTracking()
                .Include(t => t.ExpenseItem)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (transaction is null)
                return NotFound(new { message = $"Транзакция с Id={id} не найдена" });

            return Ok(transaction.ToDto());
        }

        /// <summary>Создать транзакцию</summary>
        [HttpPost]
        [ProducesResponseType(typeof(TransactionDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TransactionDto>> Create([FromBody] TransactionUpsertDto dto)
        {
            var item = await _db.ExpenseItems.FindAsync(dto.ExpenseItemId);
            if (item is null)
                return BadRequest(new { message = $"Статья с Id={dto.ExpenseItemId} не найдена" });

            if (!item.IsActive)
                return BadRequest(new { message = "Нельзя выбрать неактивную статью расхода" });

            var date = dto.Date!.Value;
            var dayTotal = await GetDayTotalAsync(date);
            if (dayTotal + dto.Amount > DailyLimit)
                return BadRequest(new
                {
                    message = $"Превышен дневной лимит 1 000 000 ₽: за {date:yyyy-MM-dd} уже потрачено {dayTotal:N2} ₽, " +
                              $"доступно {DailyLimit - dayTotal:N2} ₽"
                });

            var transaction = new Transaction
            {
                Date = date,
                Amount = dto.Amount,
                Comment = dto.Comment?.Trim(),
                ExpenseItemId = dto.ExpenseItemId
            };

            _db.Transactions.Add(transaction);
            await _db.SaveChangesAsync();
            await _db.Entry(transaction).Reference(t => t.ExpenseItem).LoadAsync();

            return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, transaction.ToDto());
        }

        /// <summary>Изменить транзакцию</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(TransactionDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TransactionDto>> Update(int id, [FromBody] TransactionUpsertDto dto)
        {
            var transaction = await _db.Transactions
                .Include(t => t.ExpenseItem)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (transaction is null)
                return NotFound(new { message = $"Транзакция с Id={id} не найдена" });

            // блокировка поля после деактивации статьи
            if (!transaction.ExpenseItem.IsActive && dto.ExpenseItemId != transaction.ExpenseItemId)
                return BadRequest(new
                {
                    message = "Статья этой транзакции стала неактивной — менять статью запрещено. " +
                              "Можно изменить дату, сумму и комментарий."
                });

            // Смена статьи — только на существующую активную
            if (dto.ExpenseItemId != transaction.ExpenseItemId)
            {
                var newItem = await _db.ExpenseItems.FindAsync(dto.ExpenseItemId);
                if (newItem is null)
                    return BadRequest(new { message = $"Статья с Id={dto.ExpenseItemId} не найдена" });
                if (!newItem.IsActive)
                    return BadRequest(new { message = "Нельзя выбрать неактивную статью расхода" });

                transaction.ExpenseItem = newItem;
                transaction.ExpenseItemId = newItem.Id;
            }

            var date = dto.Date!.Value;
            var dayTotal = await GetDayTotalAsync(date, excludeTransactionId: id);
            if (dayTotal + dto.Amount > DailyLimit)
                return BadRequest(new
                {
                    message = $"Превышен дневной лимит 1 000 000 ₽: за {date:yyyy-MM-dd} другими транзакциями потрачено {dayTotal:N2} ₽, " +
                              $"доступно {DailyLimit - dayTotal:N2} ₽"
                });

            transaction.Date = date;
            transaction.Amount = dto.Amount;
            transaction.Comment = dto.Comment?.Trim();

            await _db.SaveChangesAsync();
            return Ok(transaction.ToDto());
        }
        /// <summary>Удалить транзакцию</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var transaction = await _db.Transactions.FindAsync(id);
            if (transaction is null)
                return NotFound(new { message = $"Транзакция с Id={id} не найдена" });

            _db.Transactions.Remove(transaction);
            await _db.SaveChangesAsync();
            return NoContent();
        }
        /// <summary>Итог дня и стикер</summary>
        /// <remarks>total < 500 - green, 500 <= total <= 2000 - yellow, total > 2000 - red.</remarks>
        [HttpGet("daily-summary")]
        [ProducesResponseType(typeof(DailySummaryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<DailySummaryDto>> GetDailySummary([FromQuery] string? date)
        {
            if (!TryParseDate(date, out var day))
                return BadRequest(new { message = "Нужна дата в формате yyyy-MM-dd, например ?date=2026-12-20" });

            var total = await GetDayTotalAsync(day);

            return Ok(new DailySummaryDto
            {
                Date = day,
                Total = total,
                Sticker = GetSticker(total)
            });
        }
        // Сумма трат за день грузится в память, т.к. SQLITE хранит decimal как Text.
        private async Task<decimal> GetDayTotalAsync(DateOnly date, int? excludeTransactionId = null)
        {
            var query = _db.Transactions.AsNoTracking().Where(t => t.Date == date);

            if (excludeTransactionId.HasValue)
                query = query.Where(t => t.Id != excludeTransactionId.Value);

            var amounts = await query.Select(t => t.Amount).ToListAsync();
            return amounts.Sum();
        }

        private static string GetSticker(decimal total) => total switch
        {
            < 500m => "green",
            <= 2000m => "yellow",   //500 или 2000 - желтый
            _ => "red"
        };

        private static bool TryParseDate(string? value, out DateOnly date) =>
            DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
    }
}
