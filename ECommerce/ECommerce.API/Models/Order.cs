
using System.ComponentModel.DataAnnotations;

namespace ECommerce.API.Models;

public class Order
{
    public int OrderId { get; set; }

    public int UserId { get; set; }

    [Required]
    public string OrderDetails { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.Now;

    [MaxLength(30)]
    public string OrderStatus { get; set; } = "Pending";

    public User? User { get; set; }
}
