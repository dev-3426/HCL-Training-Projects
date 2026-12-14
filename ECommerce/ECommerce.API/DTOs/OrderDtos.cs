using System.ComponentModel.DataAnnotations;

namespace ECommerce.API.DTOs;

public class CheckoutDto
{
    [Required(ErrorMessage = "Delivery address is required.")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "Delivery address must be between 10 and 500 characters.")]
    public string DeliveryAddress { get; set; } = string.Empty;

    [Required(ErrorMessage = "Payment method is required.")]
    [RegularExpression("^(Card|UPI|COD)$", ErrorMessage = "Payment method must be Card, UPI, or COD.")]
    public string PaymentMethod { get; set; } = "Card";

    public bool SimulatePaymentFailure { get; set; } = false;
}

public class OrderItemDto
{
    public int OrderItemId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
}

public class PaymentDto
{
    public int PaymentId { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; }
}

public class OrderResponseDto
{
    public int OrderId { get; set; }
    public int UserId { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string OrderStatus { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;
    public List<OrderItemDto> Items { get; set; } = new();
    public PaymentDto? Payment { get; set; }
}

public class UpdateOrderStatusDto
{
    [Required]
    [RegularExpression("^(Pending|Confirmed|Shipped|Delivered|Cancelled)$", ErrorMessage = "Invalid order status.")]
    public string OrderStatus { get; set; } = string.Empty;
}
