namespace SankarnarayanaTraders.Api.Models
{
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

    public class CreateItemDto
    {
        public int CategoryId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int QuantityInStock { get; set; }
    }

    public class UpdateItemDto
    {
        public decimal Price { get; set; }
        public int QuantityInStock { get; set; }
    }
}