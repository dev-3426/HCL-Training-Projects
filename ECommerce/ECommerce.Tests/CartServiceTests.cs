using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Repositories.Interfaces;
using ECommerce.API.Services.Implementations;
using Moq;

namespace ECommerce.Tests;

public class CartServiceTests
{
    private readonly Mock<ICartRepository> _repository;
    private readonly CartService _service;

    public CartServiceTests()
    {
        _repository = new Mock<ICartRepository>();
        _service = new CartService(_repository.Object);
    }

    [Fact]
    public async Task GetCartAsync_CalculatesItemSubtotalsAndTotalAmount()
    {
        var cart = new Cart
        {
            CartId = 1,
            UserId = 10,
            CartItems = new List<CartItem>
            {
                new CartItem
                {
                    CartItemId = 1,
                    CartId = 1,
                    ProductId = 5,
                    Quantity = 2,
                    Product = new Product { ProductId = 5, ProductName = "Mouse", Price = 500, StockQuantity = 10, IsActive = true }
                },
                new CartItem
                {
                    CartItemId = 2,
                    CartId = 1,
                    ProductId = 6,
                    Quantity = 3,
                    Product = new Product { ProductId = 6, ProductName = "Keyboard", Price = 1000, StockQuantity = 5, IsActive = true }
                }
            }
        };

        _repository.Setup(r => r.GetByUserIdAsync(10)).ReturnsAsync(cart);

        var result = await _service.GetCartAsync(10);

        Assert.Equal(5, result.TotalItems);
        Assert.Equal(4000m, result.TotalAmount);
        Assert.Equal(1000m, result.Items[0].Subtotal);
        Assert.Equal(3000m, result.Items[1].Subtotal);
    }

    [Fact]
    public async Task AddToCartAsync_ValidProduct_CreatesCartAndAddsItem()
    {
        var product = new Product { ProductId = 1, ProductName = "Laptop", Price = 50000, StockQuantity = 5, IsActive = true };
        var createdCart = new Cart { CartId = 100, UserId = 7, CartItems = new List<CartItem>() };
        var populatedCart = new Cart
        {
            CartId = 100,
            UserId = 7,
            CartItems = new List<CartItem>
            {
                new CartItem { CartItemId = 1, CartId = 100, ProductId = 1, Quantity = 2, Product = product }
            }
        };

        _repository.Setup(r => r.GetProductByIdAsync(1)).ReturnsAsync(product);
        _repository.SetupSequence(r => r.GetByUserIdAsync(7))
            .ReturnsAsync((Cart?)null)
            .ReturnsAsync(populatedCart);
        _repository.Setup(r => r.CreateCartAsync(It.IsAny<Cart>())).ReturnsAsync(createdCart);
        _repository.Setup(r => r.AddCartItemAsync(It.IsAny<CartItem>())).ReturnsAsync((CartItem ci) => ci);

        var result = await _service.AddToCartAsync(7, new AddToCartDto { ProductId = 1, Quantity = 2 });

        Assert.Single(result.Items);
        Assert.Equal(2, result.TotalItems);
        Assert.Equal(100000m, result.TotalAmount);
        _repository.Verify(r => r.AddCartItemAsync(It.Is<CartItem>(ci => ci.ProductId == 1 && ci.Quantity == 2)), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public async Task AddToCartAsync_ZeroOrNegativeQuantity_ThrowsArgumentException(int quantity)
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.AddToCartAsync(1, new AddToCartDto { ProductId = 1, Quantity = quantity }));
    }

    [Fact]
    public async Task AddToCartAsync_UnavailableOrInactiveProduct_ThrowsInvalidOperationException()
    {
        _repository.Setup(r => r.GetProductByIdAsync(99)).ReturnsAsync((Product?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.AddToCartAsync(1, new AddToCartDto { ProductId = 99, Quantity = 1 }));

        _repository.Setup(r => r.GetProductByIdAsync(2))
            .ReturnsAsync(new Product { ProductId = 2, ProductName = "Old", IsActive = false, StockQuantity = 10 });

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.AddToCartAsync(1, new AddToCartDto { ProductId = 2, Quantity = 1 }));
    }

    [Fact]
    public async Task AddToCartAsync_InsufficientStock_ThrowsInvalidOperationException()
    {
        var product = new Product { ProductId = 1, ProductName = "Laptop", Price = 50000, StockQuantity = 3, IsActive = true };
        var existingCart = new Cart
        {
            CartId = 10,
            UserId = 1,
            CartItems = new List<CartItem>
            {
                new CartItem { CartItemId = 1, CartId = 10, ProductId = 1, Quantity = 2, Product = product }
            }
        };

        _repository.Setup(r => r.GetProductByIdAsync(1)).ReturnsAsync(product);
        _repository.Setup(r => r.GetByUserIdAsync(1)).ReturnsAsync(existingCart);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.AddToCartAsync(1, new AddToCartDto { ProductId = 1, Quantity = 2 }));
    }

    [Fact]
    public async Task UpdateQuantityAsync_ValidQuantity_UpdatesItem()
    {
        var product = new Product { ProductId = 1, ProductName = "Laptop", Price = 50000, StockQuantity = 10, IsActive = true };
        var cart = new Cart { CartId = 1, UserId = 5 };
        var item = new CartItem { CartItemId = 11, CartId = 1, ProductId = 1, Quantity = 1, Cart = cart, Product = product };
        var updatedCart = new Cart
        {
            CartId = 1,
            UserId = 5,
            CartItems = new List<CartItem>
            {
                new CartItem { CartItemId = 11, CartId = 1, ProductId = 1, Quantity = 4, Product = product }
            }
        };

        _repository.Setup(r => r.GetCartItemByIdAsync(11)).ReturnsAsync(item);
        _repository.Setup(r => r.GetByUserIdAsync(5)).ReturnsAsync(updatedCart);

        var result = await _service.UpdateQuantityAsync(5, 11, new UpdateCartItemDto { Quantity = 4 });

        Assert.NotNull(result);
        Assert.Equal(4, result!.TotalItems);
        Assert.Equal(200000m, result.TotalAmount);
        _repository.Verify(r => r.UpdateCartItemAsync(It.Is<CartItem>(ci => ci.Quantity == 4)), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task UpdateQuantityAsync_ZeroOrNegativeQuantity_ThrowsArgumentException(int quantity)
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.UpdateQuantityAsync(5, 11, new UpdateCartItemDto { Quantity = quantity }));
    }

    [Fact]
    public async Task UpdateQuantityAsync_ExceedsStock_ThrowsInvalidOperationException()
    {
        var product = new Product { ProductId = 1, ProductName = "Laptop", Price = 50000, StockQuantity = 2, IsActive = true };
        var item = new CartItem { CartItemId = 11, CartId = 1, ProductId = 1, Quantity = 1, Cart = new Cart { CartId = 1, UserId = 5 }, Product = product };

        _repository.Setup(r => r.GetCartItemByIdAsync(11)).ReturnsAsync(item);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.UpdateQuantityAsync(5, 11, new UpdateCartItemDto { Quantity = 5 }));
    }

    [Fact]
    public async Task RemoveItemAsync_ExistingItem_RemovesItem()
    {
        var item = new CartItem { CartItemId = 11, CartId = 1, ProductId = 1, Quantity = 1, Cart = new Cart { CartId = 1, UserId = 5 } };
        var emptyCart = new Cart { CartId = 1, UserId = 5, CartItems = new List<CartItem>() };

        _repository.Setup(r => r.GetCartItemByIdAsync(11)).ReturnsAsync(item);
        _repository.Setup(r => r.GetByUserIdAsync(5)).ReturnsAsync(emptyCart);

        var result = await _service.RemoveItemAsync(5, 11);

        Assert.NotNull(result);
        Assert.Empty(result!.Items);
        _repository.Verify(r => r.RemoveCartItemAsync(item), Times.Once);
    }

    [Fact]
    public async Task RemoveItemAsync_MissingOrOtherUserItem_ReturnsNull()
    {
        _repository.Setup(r => r.GetCartItemByIdAsync(999)).ReturnsAsync((CartItem?)null);
        Assert.Null(await _service.RemoveItemAsync(5, 999));

        _repository.Setup(r => r.GetCartItemByIdAsync(12))
            .ReturnsAsync(new CartItem { CartItemId = 12, Cart = new Cart { CartId = 2, UserId = 99 } });
        Assert.Null(await _service.RemoveItemAsync(5, 12));
    }
}
