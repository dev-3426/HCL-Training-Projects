using System.ComponentModel.DataAnnotations;

namespace ECommerce.API.Models;

public class CartItem
{
    public int CartItemId { get; set; }

    public int CartId { get; set; }

    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; } = 1;

    public Cart? Cart { get; set; }

    public Product? Product { get; set; }
}
