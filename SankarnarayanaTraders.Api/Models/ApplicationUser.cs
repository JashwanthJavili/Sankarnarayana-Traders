using Microsoft.AspNetCore.Identity;

namespace SankarnarayanaTraders.Api.Models
{
    public class ApplicationUser : IdentityUser<int>
    {
        public string? Name { get; set; }
        public string? Phone { get; set; }
    }
}