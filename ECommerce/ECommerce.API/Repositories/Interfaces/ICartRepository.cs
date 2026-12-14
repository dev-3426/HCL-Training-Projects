using ECommerce.API.Models;

namespace ECommerce.API.Repositories.Interfaces;

public interface ICartRepository
{
    Task<Cart?> GetByUserIdAsync(int userId);
    Task<Cart> CreateCartAsync(Cart cart);
    Task<CartItem?> GetCartItemByIdAsync(int cartItemId);
    Task<CartItem> AddCartItemAsync(CartItem item);
    Task UpdateCartItemAsync(CartItem item);
    Task RemoveCartItemAsync(CartItem item);
    Task ClearCartAsync(int cartId);
    Task<Product?> GetProductByIdAsync(int productId);
}
