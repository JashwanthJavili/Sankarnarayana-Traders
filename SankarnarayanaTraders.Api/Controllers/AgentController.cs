using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SankarnarayanaTraders.Api.Data;
using SankarnarayanaTraders.Api.Models;
using System.Threading.Tasks;

namespace SankarnarayanaTraders.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "ShopOwnerOnly")]
    public class AgentController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;

        public AgentController(UserManager<ApplicationUser> userManager, AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAgent([FromBody] CreateAgentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (string.IsNullOrWhiteSpace(dto.UserName))
            {
                return BadRequest("Username is required.");
            }

            var agent = new ApplicationUser
            {
                UserName = dto.UserName,
                Email = dto.Email,
                PhoneNumber = dto.Phone,
                Name = dto.Name
            };

            var result = await _userManager.CreateAsync(agent, dto.InitialPassword);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            await _userManager.AddToRoleAsync(agent, "Agent");
            return Ok(new AgentDto
            {
                Id = agent.Id,
                UserName = agent.UserName, // Non-null due to CreateAgentDto validation
                Name = agent.Name ?? string.Empty,
                Phone = agent.PhoneNumber ?? string.Empty,
                Email = agent.Email
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetAgents()
        {
            var agents = await _userManager.GetUsersInRoleAsync("Agent");
            var agentDtos = agents.Select(a => new AgentDto
            {
                Id = a.Id,
                UserName = a.UserName ?? string.Empty, // UserName is required by Identity
                Name = a.Name ?? string.Empty,
                Phone = a.PhoneNumber ?? string.Empty,
                Email = a.Email
            }).ToList();

            return Ok(agentDtos);
        }

        [HttpPut("{id}/reset-password")]
        public async Task<IActionResult> ResetAgentPassword(int id, [FromBody] ResetAgentPasswordDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var agent = await _userManager.FindByIdAsync(id.ToString());
            if (agent == null || !(await _userManager.IsInRoleAsync(agent, "Agent")))
            {
                return NotFound("Agent not found.");
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(agent);
            var result = await _userManager.ResetPasswordAsync(agent, token, dto.NewPassword);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok(new { message = "Password reset successfully." });
        }
    }
}