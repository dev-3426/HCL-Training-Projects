namespace ECommerce.API.Models;

public class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public int CategoryId { get; set; }

    public bool IsActive { get; set; } = true;

    public Category? Category { get; set; }

    public ICollection<CartItem> CartItems { get; set; }
        = new List<CartItem>();
}