using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SankarnarayanaTraders.Api.Data;
using SankarnarayanaTraders.Api.Models;
using System.Security.Claims;

namespace SankarnarayanaTraders.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "AgentOnly")]
    public class AgentDashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AgentDashboardController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("orders")]
        public async Task<IActionResult> GetOrders()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out var userId))
            {
                return Unauthorized("Invalid user ID.");
            }

            var orders = await _context.Orders
                .Where(o => o.AgentId == userId)
                .Include(o => o.Customer)
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    CustomerName = o.Customer.Name,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status
                })
                .ToListAsync();

            return Ok(orders);
        }

        [HttpPut("orders/{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDto dto)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out var userId))
            {
                return Unauthorized("Invalid user ID.");
            }

            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == id && o.AgentId == userId);

            if (order == null)
            {
                return NotFound("Order not found.");
            }

            order.Status = dto.Status;
            await _context.SaveChangesAsync();
            return Ok(new { message = "Order status updated." });
        }
    }

    public class UpdateOrderStatusDto
    {
        public string Status { get; set; } = string.Empty;
    }
}