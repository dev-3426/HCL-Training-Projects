using ECommerce.API.DTOs;

namespace ECommerce.API.Services.Interfaces;

public interface ICartService
{
    Task<CartResponseDto> GetCartAsync(int userId);
    Task<CartResponseDto> AddToCartAsync(int userId, AddToCartDto dto);
    Task<CartResponseDto?> UpdateQuantityAsync(int userId, int cartItemId, UpdateCartItemDto dto);
    Task<CartResponseDto?> RemoveItemAsync(int userId, int cartItemId);
    Task ClearCartAsync(int userId);
}
