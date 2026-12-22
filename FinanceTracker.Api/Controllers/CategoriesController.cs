using FinanceTracker.Api.Data;
using FinanceTracker.Api.Dtos;
using FinanceTracker.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Api.Controllers
{
    [ApiController]
    [Route("api/categories")]
    [Produces("application/json")]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public CategoriesController(AppDbContext db) => _db = db;

        /// <summary>Список всех категорий расходов</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CategoryDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll([FromQuery] bool? isActive)
        {
            var query = _db.Categories.AsNoTracking();

            if (isActive.HasValue)
                query = query.Where(c => c.IsActive == isActive.Value);

            var categories = await query.OrderByDescending(c => c.IsActive).ToListAsync();
            return Ok(categories.Select(c => c.ToDto()));
        }


        /// <summary>Получить категорию по id</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CategoryDto>> GetById(int id)
        {
            var category = await _db.Categories.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category is null)
                return NotFound(new { message = $"Категория с Id={id} не найдена" });

            return Ok(category.ToDto());
        }
        /// <summary>Создать категорию</summary>
        [HttpPost]
        [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CategoryDto>> Create([FromBody] CategoryUpsertDto dto)
        {
            var category = new Category
            {
                Name = dto.Name.Trim(),
                MonthlyBudget = dto.MonthlyBudget,
                IsActive = dto.IsActive
            };

            _db.Categories.Add(category);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = category.Id }, category.ToDto());
        }
        /// <summary>Изменить категорию</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CategoryDto>> Update(int id, [FromBody] CategoryUpsertDto dto)
        {
            var category = await _db.Categories.FindAsync(id);
            if (category is null)
                return NotFound(new { message = $"Категория с Id={id} не найдена" });

            category.Name = dto.Name.Trim();
            category.MonthlyBudget = dto.MonthlyBudget;
            category.IsActive = dto.IsActive;

            await _db.SaveChangesAsync();
            return Ok(category.ToDto());
        }
        /// <summary>Удалить категорию</summary>
        /// <remarks>Нельзя удалить категорию, у которой есть статьи расходов (409). Сначала удалите или перенесите статьи.</remarks>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _db.Categories.FindAsync(id);
            if (category is null)
                return NotFound(new { message = $"Категория с Id={id} не найдена" });

            var hasItems = await _db.ExpenseItems.AnyAsync(i => i.CategoryId == id);
            if (hasItems)
                return Conflict(new
                {
                    message = "Нельзя удалить категорию: к ней привязаны статьи расходов. " +
                              "Удалите статьи или деактивируйте категорию (isActive = false)."
                });

            _db.Categories.Remove(category);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
