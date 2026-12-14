using ECommerce.API.Models;

namespace ECommerce.API.Repositories.Interfaces;

public interface IOrderRepository
{
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
    Task<Cart?> GetCartWithItemsByUserIdAsync(int userId);
    Task<Order> CreateOrderAsync(Order order);
    Task UpdateProductAsync(Product product);
    Task ClearCartAsync(int cartId);
    Task<List<Order>> GetOrdersByUserIdAsync(int userId);
    Task<Order?> GetOrderByIdAsync(int orderId);
    Task UpdateOrderAsync(Order order);
}
