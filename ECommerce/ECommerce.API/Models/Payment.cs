using System.ComponentModel.DataAnnotations;

namespace ECommerce.API.Models;

public class Payment
{
    public int PaymentId { get; set; }

    public int OrderId { get; set; }

    [Required]
    [MaxLength(50)]
    public string PaymentMethod { get; set; } = "Card";

    public decimal Amount { get; set; }

    [Required]
    [MaxLength(30)]
    public string PaymentStatus { get; set; } = "Pending";

    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

    public Order? Order { get; set; }
}
