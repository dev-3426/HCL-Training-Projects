using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Repositories.Interfaces;
using ECommerce.API.Services.Implementations;
using Moq;

namespace ECommerce.Tests;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _repository;
    private readonly OrderService _service;

    public OrderServiceTests()
    {
        _repository = new Mock<IOrderRepository>();
        _service = new OrderService(_repository.Object);
    }

    [Fact]
    public async Task CheckoutAsync_ValidCart_CreatesOrderDeductsStockAndCommitsTransaction()
    {
        var product1 = new Product { ProductId = 1, ProductName = "Laptop", Price = 50000m, StockQuantity = 5, IsActive = true };
        var product2 = new Product { ProductId = 2, ProductName = "Mouse", Price = 500m, StockQuantity = 10, IsActive = true };
        var cart = new Cart
        {
            CartId = 10,
            UserId = 7,
            CartItems = new List<CartItem>
            {
                new CartItem { CartItemId = 1, CartId = 10, ProductId = 1, Quantity = 1, Product = product1 },
                new CartItem { CartItemId = 2, CartId = 10, ProductId = 2, Quantity = 2, Product = product2 }
            }
        };

        _repository.Setup(r => r.GetCartWithItemsByUserIdAsync(7)).ReturnsAsync(cart);
        _repository.Setup(r => r.CreateOrderAsync(It.IsAny<Order>()))
            .ReturnsAsync((Order o) =>
            {
                o.OrderId = 99;
                return o;
            });

        var result = await _service.CheckoutAsync(7, new CheckoutDto
        {
            DeliveryAddress = "123 Anna Salai, Chennai - 600002",
            PaymentMethod = "Card"
        });

        Assert.Equal(99, result.OrderId);
        Assert.Equal(51000m, result.TotalAmount);
        Assert.Equal("Confirmed", result.OrderStatus);
        Assert.NotNull(result.Payment);
        Assert.Equal("Completed", result.Payment!.PaymentStatus);
        Assert.Equal(4, product1.StockQuantity);
        Assert.Equal(8, product2.StockQuantity);
        Assert.Equal(50000m, result.Items[0].UnitPrice);

        _repository.Verify(r => r.BeginTransactionAsync(), Times.Once);
        _repository.Verify(r => r.ClearCartAsync(10), Times.Once);
        _repository.Verify(r => r.CommitTransactionAsync(), Times.Once);
        _repository.Verify(r => r.RollbackTransactionAsync(), Times.Never);
    }

    [Fact]
    public async Task CheckoutAsync_EmptyCart_ThrowsInvalidOperationExceptionAndRollsBack()
    {
        _repository.Setup(r => r.GetCartWithItemsByUserIdAsync(7))
            .ReturnsAsync(new Cart { CartId = 10, UserId = 7, CartItems = new List<CartItem>() });

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.CheckoutAsync(7, new CheckoutDto { DeliveryAddress = "123 Main Street, City", PaymentMethod = "Card" }));

        _repository.Verify(r => r.RollbackTransactionAsync(), Times.Once);
        _repository.Verify(r => r.CommitTransactionAsync(), Times.Never);
    }

    [Fact]
    public async Task CheckoutAsync_InvalidQuantity_ThrowsArgumentExceptionAndRollsBack()
    {
        var product = new Product { ProductId = 1, ProductName = "Laptop", Price = 50000m, StockQuantity = 5, IsActive = true };
        var cart = new Cart
        {
            CartId = 10,
            UserId = 7,
            CartItems = new List<CartItem>
            {
                new CartItem { CartItemId = 1, CartId = 10, ProductId = 1, Quantity = 0, Product = product }
            }
        };

        _repository.Setup(r => r.GetCartWithItemsByUserIdAsync(7)).ReturnsAsync(cart);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.CheckoutAsync(7, new CheckoutDto { DeliveryAddress = "123 Main Street, City", PaymentMethod = "Card" }));

        _repository.Verify(r => r.RollbackTransactionAsync(), Times.Once);
        _repository.Verify(r => r.CommitTransactionAsync(), Times.Never);
    }

    [Fact]
    public async Task CheckoutAsync_InsufficientStock_ThrowsInvalidOperationExceptionAndRollsBack()
    {
        var product = new Product { ProductId = 1, ProductName = "Laptop", Price = 50000m, StockQuantity = 1, IsActive = true };
        var cart = new Cart
        {
            CartId = 10,
            UserId = 7,
            CartItems = new List<CartItem>
            {
                new CartItem { CartItemId = 1, CartId = 10, ProductId = 1, Quantity = 3, Product = product }
            }
        };

        _repository.Setup(r => r.GetCartWithItemsByUserIdAsync(7)).ReturnsAsync(cart);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.CheckoutAsync(7, new CheckoutDto { DeliveryAddress = "123 Main Street, City", PaymentMethod = "Card" }));

        _repository.Verify(r => r.RollbackTransactionAsync(), Times.Once);
        _repository.Verify(r => r.CommitTransactionAsync(), Times.Never);
    }

    [Fact]
    public async Task CheckoutAsync_DatabaseOrInventoryFailure_RollsBackTransaction()
    {
        var product = new Product { ProductId = 1, ProductName = "Laptop", Price = 50000m, StockQuantity = 5, IsActive = true };
        var cart = new Cart
        {
            CartId = 10,
            UserId = 7,
            CartItems = new List<CartItem>
            {
                new CartItem { CartItemId = 1, CartId = 10, ProductId = 1, Quantity = 1, Product = product }
            }
        };

        _repository.Setup(r => r.GetCartWithItemsByUserIdAsync(7)).ReturnsAsync(cart);
        _repository.Setup(r => r.UpdateProductAsync(It.IsAny<Product>())).ThrowsAsync(new Exception("DB failure"));

        await Assert.ThrowsAsync<Exception>(() =>
            _service.CheckoutAsync(7, new CheckoutDto { DeliveryAddress = "123 Main Street, City", PaymentMethod = "Card" }));

        _repository.Verify(r => r.RollbackTransactionAsync(), Times.Once);
        _repository.Verify(r => r.CommitTransactionAsync(), Times.Never);
        _repository.Verify(r => r.ClearCartAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task CheckoutAsync_SimulatedPaymentFailure_RollsBackAndDoesNotCreateOrder()
    {
        var product = new Product { ProductId = 1, ProductName = "Laptop", Price = 50000m, StockQuantity = 5, IsActive = true };
        var cart = new Cart
        {
            CartId = 10,
            UserId = 7,
            CartItems = new List<CartItem>
            {
                new CartItem { CartItemId = 1, CartId = 10, ProductId = 1, Quantity = 1, Product = product }
            }
        };

        _repository.Setup(r => r.GetCartWithItemsByUserIdAsync(7)).ReturnsAsync(cart);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.CheckoutAsync(7, new CheckoutDto
            {
                DeliveryAddress = "123 Main Street, City",
                PaymentMethod = "Card",
                SimulatePaymentFailure = true
            }));

        _repository.Verify(r => r.CreateOrderAsync(It.IsAny<Order>()), Times.Never);
        _repository.Verify(r => r.ClearCartAsync(It.IsAny<int>()), Times.Never);
        _repository.Verify(r => r.RollbackTransactionAsync(), Times.Once);
    }

    [Fact]
    public async Task CheckoutAsync_CashOnDelivery_CreatesPendingPayment()
    {
        var product = new Product { ProductId = 1, ProductName = "Laptop", Price = 50000m, StockQuantity = 5, IsActive = true };
        var cart = new Cart
        {
            CartId = 10,
            UserId = 7,
            CartItems = new List<CartItem>
            {
                new CartItem { CartItemId = 1, CartId = 10, ProductId = 1, Quantity = 1, Product = product }
            }
        };

        _repository.Setup(r => r.GetCartWithItemsByUserIdAsync(7)).ReturnsAsync(cart);
        _repository.Setup(r => r.CreateOrderAsync(It.IsAny<Order>()))
            .ReturnsAsync((Order order) => order);

        var result = await _service.CheckoutAsync(7, new CheckoutDto
        {
            DeliveryAddress = "123 Main Street, City",
            PaymentMethod = "COD"
        });

        Assert.NotNull(result.Payment);
        Assert.Equal("COD", result.Payment!.PaymentMethod);
        Assert.Equal("Pending", result.Payment.PaymentStatus);
        _repository.Verify(r => r.CommitTransactionAsync(), Times.Once);
    }

    [Fact]
    public async Task GetMyOrdersAsync_And_GetOrderByIdAsync_EnforceOwnership()
    {
        var orders = new List<Order>
        {
            new Order { OrderId = 1, UserId = 7, TotalAmount = 1000m, OrderStatus = "Confirmed", DeliveryAddress = "Addr 1" }
        };

        _repository.Setup(r => r.GetOrdersByUserIdAsync(7)).ReturnsAsync(orders);
        _repository.Setup(r => r.GetOrderByIdAsync(1)).ReturnsAsync(orders[0]);

        var history = await _service.GetMyOrdersAsync(7);
        Assert.Single(history);
        Assert.Equal(1, history[0].OrderId);

        var owned = await _service.GetOrderByIdAsync(7, 1);
        Assert.NotNull(owned);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _service.GetOrderByIdAsync(99, 1));
    }

    [Fact]
    public async Task CancelOrderAsync_EligibleOrder_CancelsRestoresStockAndRefundsPayment()
    {
        var product = new Product { ProductId = 1, ProductName = "Laptop", StockQuantity = 3 };
        var order = new Order
        {
            OrderId = 5,
            UserId = 7,
            OrderStatus = "Confirmed",
            OrderItems = new List<OrderItem>
            {
                new OrderItem { OrderItemId = 1, ProductId = 1, Quantity = 2, UnitPrice = 50000m, Product = product }
            },
            Payment = new Payment { PaymentId = 1, PaymentMethod = "Card", Amount = 100000m, PaymentStatus = "Completed" }
        };

        _repository.Setup(r => r.GetOrderByIdAsync(5)).ReturnsAsync(order);

        var result = await _service.CancelOrderAsync(7, 5);

        Assert.NotNull(result);
        Assert.Equal("Cancelled", result!.OrderStatus);
        Assert.Equal("Refunded", result.Payment!.PaymentStatus);
        Assert.Equal(5, product.StockQuantity);
        _repository.Verify(r => r.CommitTransactionAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_ValidStatus_UpdatesOrder()
    {
        var order = new Order
        {
            OrderId = 5,
            UserId = 7,
            OrderStatus = "Confirmed",
            DeliveryAddress = "123 Main Street, City"
        };

        _repository.Setup(r => r.GetOrderByIdAsync(5)).ReturnsAsync(order);

        var result = await _service.UpdateOrderStatusAsync(5, "Shipped");

        Assert.NotNull(result);
        Assert.Equal("Shipped", result!.OrderStatus);
        _repository.Verify(r => r.UpdateOrderAsync(order), Times.Once);
    }

    [Fact]
    public async Task CancelOrderAsync_PendingPayment_MarksPaymentCancelled()
    {
        var order = new Order
        {
            OrderId = 5,
            UserId = 7,
            OrderStatus = "Pending",
            DeliveryAddress = "123 Main Street, City",
            Payment = new Payment { PaymentMethod = "COD", PaymentStatus = "Pending" }
        };

        _repository.Setup(r => r.GetOrderByIdAsync(5)).ReturnsAsync(order);

        var result = await _service.CancelOrderAsync(7, 5);

        Assert.NotNull(result);
        Assert.Equal("Cancelled", result!.OrderStatus);
        Assert.Equal("Cancelled", result.Payment!.PaymentStatus);
    }

    [Theory]
    [InlineData("Shipped")]
    [InlineData("Delivered")]
    [InlineData("Cancelled")]
    public async Task CancelOrderAsync_IneligibleStatus_ThrowsInvalidOperationException(string status)
    {
        var order = new Order
        {
            OrderId = 5,
            UserId = 7,
            OrderStatus = status
        };

        _repository.Setup(r => r.GetOrderByIdAsync(5)).ReturnsAsync(order);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CancelOrderAsync(7, 5));
        _repository.Verify(r => r.UpdateOrderAsync(It.IsAny<Order>()), Times.Never);
    }
}
