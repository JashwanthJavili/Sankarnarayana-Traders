using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SankarnarayanaTraders.Mobile.Services
{
    public class InventoryService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://localhost:7177/api/";
        private const string TokenKey = "auth_token";

        public InventoryService()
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

        public async Task<(bool Success, CategoryDto? Category, string? Error)> CreateCategoryAsync(string name)
        {
            try
            {
                var request = new { Name = name };
                var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("inventory/categories", content);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var category = JsonSerializer.Deserialize<CategoryDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    return (true, category, null);
                }

                var error = await response.Content.ReadAsStringAsync();
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return (false, null, "Unauthorized: Please log in again.");
                }
                return (false, null, error);
            }
            catch (Exception ex)
            {
                return (false, null, $"Failed to connect to the server: {ex.Message}");
            }
        }

        public async Task<(bool Success, List<CategoryDto> Categories, string? Error)> GetCategoriesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("inventory/categories");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var categories = JsonSerializer.Deserialize<List<CategoryDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    return (true, categories ?? new List<CategoryDto>(), null);
                }

                var error = await response.Content.ReadAsStringAsync();
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return (false, new List<CategoryDto>(), "Unauthorized: Please log in again.");
                }
                return (false, new List<CategoryDto>(), error);
            }
            catch (Exception ex)
            {
                return (false, new List<CategoryDto>(), $"Failed to connect to the server: {ex.Message}");
            }
        }

        public async Task<(bool Success, List<ItemDto> Items, string? Error)> GetItemsAsync(int? categoryId)
        {
            try
            {
                var url = "inventory/items";
                if (categoryId.HasValue)
                {
                    url += $"?categoryId={categoryId.Value}";
                }
                var response = await _httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var items = JsonSerializer.Deserialize<List<ItemDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    return (true, items ?? new List<ItemDto>(), null);
                }

                var error = await response.Content.ReadAsStringAsync();
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return (false, new List<ItemDto>(), "Unauthorized: Please log in again.");
                }
                return (false, new List<ItemDto>(), error);
            }
            catch (Exception ex)
            {
                return (false, new List<ItemDto>(), $"Failed to connect to the server: {ex.Message}");
            }
        }

        public async Task<(bool Success, ItemDto? Item, string? Error)> CreateItemAsync(int categoryId, string itemName, decimal price, int quantityInStock)
        {
            try
            {
                var request = new { CategoryId = categoryId, ItemName = itemName, Price = price, QuantityInStock = quantityInStock };
                var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("inventory/items", content);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var item = JsonSerializer.Deserialize<ItemDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    return (true, item, null);
                }

                var error = await response.Content.ReadAsStringAsync();
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return (false, null, "Unauthorized: Please log in again.");
                }
                return (false, null, error);
            }
            catch (Exception ex)
            {
                return (false, null, $"Failed to connect to the server: {ex.Message}");
            }
        }

        public async Task<(bool Success, string? Error)> UpdateItemAsync(int itemId, decimal price, int quantityInStock)
        {
            try
            {
                var request = new { Price = price, QuantityInStock = quantityInStock };
                var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"inventory/items/{itemId}", content);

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

        public async Task<(bool Success, string? Error)> DeleteItemAsync(int itemId)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"inventory/items/{itemId}");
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

    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class ItemDto
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int QuantityInStock { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}