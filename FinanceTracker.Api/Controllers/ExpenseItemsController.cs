using FinanceTracker.Api.Data;
using FinanceTracker.Api.Dtos;
using FinanceTracker.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Api.Controllers
{
    [ApiController]
    [Route("api/expense-items")]
    [Produces("application/json")]
    public class ExpenseItemsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ExpenseItemsController(AppDbContext db) => _db = db;

        /// <summary>Список статей расходов</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ExpenseItemDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ExpenseItemDto>>> GetAll(
        [FromQuery] int? categoryId, [FromQuery] bool? isActive)
        {
            IQueryable<ExpenseItem> query = _db.ExpenseItems.AsNoTracking().Include(i => i.Category);

            if (categoryId.HasValue)
                query = query.Where(i => i.CategoryId == categoryId.Value);

            if (isActive.HasValue)
                query = query.Where(i => i.IsActive == isActive.Value);

            var items = await query.OrderBy(i => i.Id).ToListAsync();
            return Ok(items.Select(i => i.ToDto()));
        }

        /// <summary>Получить статью расхода по Id</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ExpenseItemDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ExpenseItemDto>> GetById(int id)
        {
            var item = await _db.ExpenseItems.AsNoTracking()
                .Include(i => i.Category)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (item is null)
                return NotFound(new { message = $"Статья с Id={id} не найдена" });

            return Ok(item.ToDto());
        }

        /// <summary>Создать статью расхода</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ExpenseItemDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ExpenseItemDto>> Create([FromBody] ExpenseItemUpsertDto dto)
        {
            var categoryExists = await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId);
            if (!categoryExists)
                return BadRequest(new { message = $"Категория с Id={dto.CategoryId} не найдена" });

            var item = new ExpenseItem
            {
                Name = dto.Name.Trim(),
                CategoryId = dto.CategoryId,
                IsActive = dto.IsActive
            };

            _db.ExpenseItems.Add(item);
            await _db.SaveChangesAsync();

            // подгружаем категорию
            await _db.Entry(item).Reference(i => i.Category).LoadAsync();

            return CreatedAtAction(nameof(GetById), new { id = item.Id }, item.ToDto());
        }

        /// <summary>Изменить статью расхода (название, категория, активность)</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ExpenseItemDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ExpenseItemDto>> Update(int id, [FromBody] ExpenseItemUpsertDto dto)
        {
            var item = await _db.ExpenseItems.FindAsync(id);
            if (item is null)
                return NotFound(new { message = $"Статья с Id={id} не найдена" });

            var categoryExists = await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId);
            if (!categoryExists)
                return BadRequest(new { message = $"Категория с Id={dto.CategoryId} не найдена" });

            item.Name = dto.Name.Trim();
            item.CategoryId = dto.CategoryId;
            item.IsActive = dto.IsActive;

            await _db.SaveChangesAsync();
            await _db.Entry(item).Reference(i => i.Category).LoadAsync();

            return Ok(item.ToDto());
        }

        /// <summary>Удалить статью расхода</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.ExpenseItems.FindAsync(id);
            if (item is null)
                return NotFound(new { message = $"Статья с Id={id} не найдена" });

            var hasTransactions = await _db.Transactions.AnyAsync(t => t.ExpenseItemId == id);
            if (hasTransactions)
                return Conflict(new
                {
                    message = "Нельзя удалить статью: по ней есть транзакции. \n" +
                              "Деактивируйте статью (isActive = false) — история трат сохранится."
                });

            _db.ExpenseItems.Remove(item);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
