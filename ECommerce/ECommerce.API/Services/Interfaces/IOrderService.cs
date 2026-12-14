using ECommerce.API.DTOs;

namespace ECommerce.API.Services.Interfaces;

public interface IOrderService
{
    Task<OrderResponseDto> CheckoutAsync(int userId, CheckoutDto dto);
    Task<List<OrderResponseDto>> GetMyOrdersAsync(int userId);
    Task<OrderResponseDto?> GetOrderByIdAsync(int userId, int orderId, bool isAdmin = false);
    Task<OrderResponseDto?> CancelOrderAsync(int userId, int orderId, bool isAdmin = false);
    Task<OrderResponseDto?> UpdateOrderStatusAsync(int orderId, string newStatus);
}
