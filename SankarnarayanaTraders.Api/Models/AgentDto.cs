namespace SankarnarayanaTraders.Api.Models
{
    public class CreateAgentDto
    {
        public string UserName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string InitialPassword { get; set; } = string.Empty;
    }

    public class AgentDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
    }

    public class ResetAgentPasswordDto
    {
        public string NewPassword { get; set; } = string.Empty;
    }
}