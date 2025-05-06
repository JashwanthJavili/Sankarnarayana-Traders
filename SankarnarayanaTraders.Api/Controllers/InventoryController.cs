using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SankarnarayanaTraders.Api.Data;
using SankarnarayanaTraders.Api.Models;

namespace SankarnarayanaTraders.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "ShopOwnerOnly")]
    public class InventoryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InventoryController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _context.Categories
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToListAsync();
            return Ok(categories);
        }

        [HttpPost("categories")]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest("Category name is required.");
            }

            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Name.ToLower() == dto.Name.ToLower());
            if (categoryExists)
            {
                return BadRequest("A category with this name already exists.");
            }

            var category = new Category
            {
                Name = dto.Name
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            var categoryDto = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name
            };

            return Ok(categoryDto);
        }

        [HttpGet("items")]
        public async Task<IActionResult> GetItems([FromQuery] int? categoryId)
        {
            var query = _context.Items
                .Include(i => i.Category)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(i => i.CategoryId == categoryId.Value);
            }

            var items = await query
                .Select(i => new ItemDto
                {
                    Id = i.Id,
                    CategoryId = i.CategoryId,
                    ItemName = i.ItemName,
                    Price = i.Price,
                    QuantityInStock = i.QuantityInStock,
                    CategoryName = i.Category.Name
                })
                .ToListAsync();

            return Ok(items);
        }

        [HttpPost("items")]
        public async Task<IActionResult> CreateItem([FromBody] CreateItemDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (dto.Price < 0 || dto.QuantityInStock < 0)
            {
                return BadRequest("Price and quantity must be non-negative.");
            }

            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);
            if (!categoryExists)
            {
                return BadRequest("Category does not exist.");
            }

            var itemExists = await _context.Items
                .AnyAsync(i => i.CategoryId == dto.CategoryId && i.ItemName == dto.ItemName);
            if (itemExists)
            {
                return BadRequest("An item with this name already exists in the category.");
            }

            var item = new Item
            {
                CategoryId = dto.CategoryId,
                ItemName = dto.ItemName,
                Price = dto.Price,
                QuantityInStock = dto.QuantityInStock
            };

            _context.Items.Add(item);
            await _context.SaveChangesAsync();

            var itemDto = new ItemDto
            {
                Id = item.Id,
                CategoryId = item.CategoryId,
                ItemName = item.ItemName,
                Price = item.Price,
                QuantityInStock = item.QuantityInStock,
                CategoryName = (await _context.Categories.FindAsync(item.CategoryId))!.Name
            };

            return Ok(itemDto);
        }

        [HttpPut("items/{id}")]
        public async Task<IActionResult> UpdateItem(int id, [FromBody] UpdateItemDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (dto.Price < 0 || dto.QuantityInStock < 0)
            {
                return BadRequest("Price and quantity must be non-negative.");
            }

            var item = await _context.Items.FindAsync(id);
            if (item == null)
            {
                return NotFound("Item not found.");
            }

            item.Price = dto.Price;
            item.QuantityInStock = dto.QuantityInStock;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Item updated successfully." });
        }

        [HttpDelete("items/{id}")]
        public async Task<IActionResult> DeleteItem(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null)
            {
                return NotFound("Item not found.");
            }

            _context.Items.Remove(item);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Item deleted successfully." });
        }
    }

    public class CreateCategoryDto
    {
        public string Name { get; set; } = string.Empty;
    }
}