using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Repositories.Interfaces;
using ECommerce.API.Services.Interfaces;

namespace ECommerce.API.Services.Implementations;

public class CartService : ICartService
{
    private readonly ICartRepository _repository;

    public CartService(ICartRepository repository)
    {
        _repository = repository;
    }

    public async Task<CartResponseDto> GetCartAsync(int userId)
    {
        var cart = await _repository.GetByUserIdAsync(userId);
        if (cart == null)
        {
            return new CartResponseDto { UserId = userId };
        }

        return MapToResponse(cart);
    }

    public async Task<CartResponseDto> AddToCartAsync(int userId, AddToCartDto dto)
    {
        if (dto.Quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.");
        }

        var product = await _repository.GetProductByIdAsync(dto.ProductId);
        if (product == null || !product.IsActive)
        {
            throw new InvalidOperationException("Product is unavailable.");
        }

        var cart = await _repository.GetByUserIdAsync(userId);
        if (cart == null)
        {
            cart = await _repository.CreateCartAsync(new Cart
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
        }

        var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == dto.ProductId);
        var desiredQuantity = (existingItem?.Quantity ?? 0) + dto.Quantity;

        if (desiredQuantity > product.StockQuantity)
        {
            throw new InvalidOperationException(
                $"Insufficient stock. Only {product.StockQuantity} unit(s) available.");
        }

        if (existingItem != null)
        {
            existingItem.Quantity = desiredQuantity;
            await _repository.UpdateCartItemAsync(existingItem);
        }
        else
        {
            await _repository.AddCartItemAsync(new CartItem
            {
                CartId = cart.CartId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity
            });
        }

        var updatedCart = await _repository.GetByUserIdAsync(userId);
        return MapToResponse(updatedCart ?? cart);
    }

    public async Task<CartResponseDto?> UpdateQuantityAsync(int userId, int cartItemId, UpdateCartItemDto dto)
    {
        if (dto.Quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.");
        }

        var item = await _repository.GetCartItemByIdAsync(cartItemId);
        if (item == null || item.Cart == null || item.Cart.UserId != userId)
        {
            return null;
        }

        var product = item.Product ?? await _repository.GetProductByIdAsync(item.ProductId);
        if (product == null || !product.IsActive)
        {
            throw new InvalidOperationException("Product is unavailable.");
        }

        if (dto.Quantity > product.StockQuantity)
        {
            throw new InvalidOperationException(
                $"Insufficient stock. Only {product.StockQuantity} unit(s) available.");
        }

        item.Quantity = dto.Quantity;
        await _repository.UpdateCartItemAsync(item);

        var updatedCart = await _repository.GetByUserIdAsync(userId);
        return updatedCart == null ? new CartResponseDto { UserId = userId } : MapToResponse(updatedCart);
    }

    public async Task<CartResponseDto?> RemoveItemAsync(int userId, int cartItemId)
    {
        var item = await _repository.GetCartItemByIdAsync(cartItemId);
        if (item == null || item.Cart == null || item.Cart.UserId != userId)
        {
            return null;
        }

        await _repository.RemoveCartItemAsync(item);

        var updatedCart = await _repository.GetByUserIdAsync(userId);
        return updatedCart == null ? new CartResponseDto { UserId = userId } : MapToResponse(updatedCart);
    }

    public async Task ClearCartAsync(int userId)
    {
        var cart = await _repository.GetByUserIdAsync(userId);
        if (cart != null)
        {
            await _repository.ClearCartAsync(cart.CartId);
        }
    }

    private static CartResponseDto MapToResponse(Cart cart)
    {
        var items = cart.CartItems.Select(ci =>
        {
            var unitPrice = ci.Product?.Price ?? 0m;
            return new CartItemDto
            {
                CartItemId = ci.CartItemId,
                ProductId = ci.ProductId,
                ProductName = ci.Product?.ProductName ?? string.Empty,
                CategoryName = ci.Product?.Category?.CategoryName ?? string.Empty,
                UnitPrice = unitPrice,
                Quantity = ci.Quantity,
                Subtotal = unitPrice * ci.Quantity,
                AvailableStock = ci.Product?.StockQuantity ?? 0,
                IsProductActive = ci.Product?.IsActive ?? false
            };
        }).ToList();

        return new CartResponseDto
        {
            CartId = cart.CartId,
            UserId = cart.UserId,
            Items = items,
            TotalItems = items.Sum(i => i.Quantity),
            TotalAmount = items.Sum(i => i.Subtotal)
        };
    }
}
