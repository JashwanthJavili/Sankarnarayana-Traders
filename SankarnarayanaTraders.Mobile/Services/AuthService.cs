using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SankarnarayanaTraders.Mobile.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://localhost:7177/api/";

        public AuthService()
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };
            _httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri(BaseUrl)
            };
        }

        public async Task<(bool Success, string? Token, string? Role, string? Error)> LoginAsync(string username, string password)
        {
            try
            {
                var request = new { Username = username, Password = password };
                var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("auth/login", content);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<LoginResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    return (true, result?.Token, result?.Role, null);
                }

                var error = await response.Content.ReadAsStringAsync();
                return (false, null, null, error);
            }
            catch (Exception ex)
            {
                return (false, null, null, ex.Message);
            }
        }

        public async Task<(bool IsValid, string? Role, string? Error)> ValidateTokenAsync()
        {
            try
            {
                var token = Preferences.Get("auth_token", string.Empty);
                if (string.IsNullOrEmpty(token))
                {
                    return (false, null, "No token found.");
                }

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                var response = await _httpClient.GetAsync("auth/validate");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<ValidateTokenResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    return (true, result?.Role, null);
                }

                var error = await response.Content.ReadAsStringAsync();
                return (false, null, error);
            }
            catch (Exception ex)
            {
                return (false, null, ex.Message);
            }
        }
    }

    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    public class ValidateTokenResponse
    {
        public string Role { get; set; } = string.Empty;
    }
}