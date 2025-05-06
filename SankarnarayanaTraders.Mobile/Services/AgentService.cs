using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SankarnarayanaTraders.Mobile.Services
{
    public class AgentService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://localhost:7177/api/";
        private const string TokenKey = "auth_token";

        public AgentService()
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };
            _httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri(BaseUrl)
            };
            var token = Preferences.Get(TokenKey, string.Empty);
            if (string.IsNullOrEmpty(token))
            {
                throw new InvalidOperationException("Authentication token is missing. Please log in again.");
            }
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<(bool Success, AgentDto? Agent, string? Error)> CreateAgentAsync(string userName, string name, string phone, string? email, string initialPassword)
        {
            try
            {
                Console.WriteLine($"Creating agent: {userName}, Token: {_httpClient.DefaultRequestHeaders.Authorization}");
                var request = new { UserName = userName, Name = name, Phone = phone, Email = email, InitialPassword = initialPassword };
                var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("agent", content);

                Console.WriteLine($"Response Status: {response.StatusCode}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Response Body: {json}");
                    var agent = JsonSerializer.Deserialize<AgentDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    return (true, agent, null);
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Error Response: {errorContent}");
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return (false, null, "Unauthorized: Please log in again.");
                }
                if (errorContent.Contains("DuplicateUserName"))
                {
                    return (false, null, "This username is already taken. Please choose a different one.");
                }
                return (false, null, errorContent);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                return (false, null, $"Failed to connect to the server: {ex.Message}");
            }
        }

        public async Task<(bool Success, List<AgentDto> Agents, string? Error)> GetAgentsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("agent");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var agents = JsonSerializer.Deserialize<List<AgentDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    return (true, agents ?? new List<AgentDto>(), null);
                }

                var error = await response.Content.ReadAsStringAsync();
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return (false, new List<AgentDto>(), "Unauthorized: Please log in again.");
                }
                return (false, new List<AgentDto>(), error);
            }
            catch (Exception ex)
            {
                return (false, new List<AgentDto>(), $"Failed to connect to the server: {ex.Message}");
            }
        }

        public async Task<(bool Success, string? Error)> ResetAgentPasswordAsync(int agentId, string newPassword)
        {
            try
            {
                var request = new { NewPassword = newPassword };
                var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"agent/{agentId}/reset-password", content);

                if (response.IsSuccessStatusCode)
                {
                    return (true, null);
                }

                var error = await response.Content.ReadAsStringAsync();
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return (false, "Unauthorized: Please log in again.");
                }
                return (false, error);
            }
            catch (Exception ex)
            {
                return (false, $"Failed to connect to the server: {ex.Message}");
            }
        }
    }

    public class AgentDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
    }
}