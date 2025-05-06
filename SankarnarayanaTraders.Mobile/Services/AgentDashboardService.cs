using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SankarnarayanaTraders.Mobile.Services
{
    public class AgentDashboardService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://localhost:7177/api/";
        private const string TokenKey = "auth_token";

        public AgentDashboardService()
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

        public async Task<(bool Success, List<OrderDto> Orders, string? Error)> GetOrdersAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("agentdashboard/orders");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var orders = JsonSerializer.Deserialize<List<OrderDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    return (true, orders ?? new List<OrderDto>(), null);
                }

                var error = await response.Content.ReadAsStringAsync();
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return (false, new List<OrderDto>(), "Unauthorized: Please log in again.");
                }
                return (false, new List<OrderDto>(), error);
            }
            catch (Exception ex)
            {
                return (false, new List<OrderDto>(), ex.Message);
            }
        }

        public async Task<(bool Success, string? Error)> UpdateOrderStatusAsync(int orderId, string status)
        {
            try
            {
                var request = new { Status = status };
                var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"agentdashboard/orders/{orderId}/status", content);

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
                return (false, ex.Message);
            }
        }
    }

    public class OrderDto
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";
    }
}