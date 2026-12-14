using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Repositories.Interfaces;
using ECommerce.API.Services.Interfaces;

namespace ECommerce.API.Services.Implementations;

public class OrderService : IOrderService
{
    private static readonly HashSet<string> CancellableStatuses =
        new(StringComparer.OrdinalIgnoreCase) { "Pending", "Confirmed" };

    private static readonly HashSet<string> ValidStatuses =
        new(StringComparer.OrdinalIgnoreCase) { "Pending", "Confirmed", "Shipped", "Delivered", "Cancelled" };

    private readonly IOrderRepository _repository;

    public OrderService(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<OrderResponseDto> CheckoutAsync(int userId, CheckoutDto dto)
    {
        await _repository.BeginTransactionAsync();

        try
        {
            var cart = await _repository.GetCartWithItemsByUserIdAsync(userId);
            if (cart == null || cart.CartItems.Count == 0)
            {
                throw new InvalidOperationException("Cannot checkout with an empty cart.");
            }

            var orderItems = new List<OrderItem>();
            var productsToUpdate = new List<Product>();
            decimal totalAmount = 0m;

            foreach (var cartItem in cart.CartItems)
            {
                if (cartItem.Quantity <= 0)
                {
                    throw new ArgumentException("Cart contains an item with invalid quantity.");
                }

                var product = cartItem.Product;
                if (product == null || !product.IsActive)
                {
                    throw new InvalidOperationException("One or more products in your cart are unavailable.");
                }

                if (cartItem.Quantity > product.StockQuantity)
                {
                    throw new InvalidOperationException(
                        $"Insufficient stock for {product.ProductName}. Only {product.StockQuantity} unit(s) available.");
                }

                // Capture product price at the time of order placement
                var unitPrice = product.Price;
                totalAmount += unitPrice * cartItem.Quantity;

                orderItems.Add(new OrderItem
                {
                    ProductId = product.ProductId,
                    Quantity = cartItem.Quantity,
                    UnitPrice = unitPrice,
                    Product = product
                });

                product.StockQuantity -= cartItem.Quantity;
                productsToUpdate.Add(product);
            }

            // Simulated payment processing
            if (dto.SimulatePaymentFailure)
            {
                throw new InvalidOperationException("Simulated payment failed. Order placement rolled back.");
            }

            var isCod = string.Equals(dto.PaymentMethod, "COD", StringComparison.OrdinalIgnoreCase);
            var paymentStatus = isCod ? "Pending" : "Completed";

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = totalAmount,
                OrderStatus = "Confirmed",
                DeliveryAddress = dto.DeliveryAddress.Trim(),
                OrderItems = orderItems,
                Payment = new Payment
                {
                    PaymentMethod = dto.PaymentMethod,
                    Amount = totalAmount,
                    PaymentStatus = paymentStatus,
                    PaymentDate = DateTime.UtcNow
                }
            };

            foreach (var product in productsToUpdate)
            {
                await _repository.UpdateProductAsync(product);
            }

            var createdOrder = await _repository.CreateOrderAsync(order);
            await _repository.ClearCartAsync(cart.CartId);
            await _repository.CommitTransactionAsync();

            return MapToResponse(createdOrder);
        }
        catch
        {
            await _repository.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<List<OrderResponseDto>> GetMyOrdersAsync(int userId)
    {
        var orders = await _repository.GetOrdersByUserIdAsync(userId);
        return orders.Select(MapToResponse).ToList();
    }

    public async Task<OrderResponseDto?> GetOrderByIdAsync(int userId, int orderId, bool isAdmin = false)
    {
        var order = await _repository.GetOrderByIdAsync(orderId);
        if (order == null)
        {
            return null;
        }

        if (!isAdmin && order.UserId != userId)
        {
            throw new UnauthorizedAccessException("You are not authorized to access this order.");
        }

        return MapToResponse(order);
    }

    public async Task<OrderResponseDto?> CancelOrderAsync(int userId, int orderId, bool isAdmin = false)
    {
        var order = await _repository.GetOrderByIdAsync(orderId);
        if (order == null)
        {
            return null;
        }

        if (!isAdmin && order.UserId != userId)
        {
            throw new UnauthorizedAccessException("You are not authorized to cancel this order.");
        }

        if (!CancellableStatuses.Contains(order.OrderStatus))
        {
            throw new InvalidOperationException(
                $"Order cannot be cancelled because its status is '{order.OrderStatus}'.");
        }

        await _repository.BeginTransactionAsync();
        try
        {
            foreach (var item in order.OrderItems)
            {
                if (item.Product != null)
                {
                    item.Product.StockQuantity += item.Quantity;
                    await _repository.UpdateProductAsync(item.Product);
                }
            }

            order.OrderStatus = "Cancelled";
            if (order.Payment != null)
            {
                order.Payment.PaymentStatus = string.Equals(order.Payment.PaymentStatus, "Completed", StringComparison.OrdinalIgnoreCase)
                    ? "Refunded"
                    : "Cancelled";
            }

            await _repository.UpdateOrderAsync(order);
            await _repository.CommitTransactionAsync();

            return MapToResponse(order);
        }
        catch
        {
            await _repository.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<OrderResponseDto?> UpdateOrderStatusAsync(int orderId, string newStatus)
    {
        if (!ValidStatuses.Contains(newStatus))
        {
            throw new ArgumentException($"Invalid order status: {newStatus}");
        }

        var order = await _repository.GetOrderByIdAsync(orderId);
        if (order == null)
        {
            return null;
        }

        order.OrderStatus = newStatus;
        await _repository.UpdateOrderAsync(order);
        return MapToResponse(order);
    }

    private static OrderResponseDto MapToResponse(Order order)
    {
        return new OrderResponseDto
        {
            OrderId = order.OrderId,
            UserId = order.UserId,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            OrderStatus = order.OrderStatus,
            DeliveryAddress = order.DeliveryAddress,
            Items = order.OrderItems.Select(oi => new OrderItemDto
            {
                OrderItemId = oi.OrderItemId,
                ProductId = oi.ProductId,
                ProductName = oi.Product?.ProductName ?? string.Empty,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice,
                Subtotal = oi.UnitPrice * oi.Quantity
            }).ToList(),
            Payment = order.Payment == null ? null : new PaymentDto
            {
                PaymentId = order.Payment.PaymentId,
                PaymentMethod = order.Payment.PaymentMethod,
                Amount = order.Payment.Amount,
                PaymentStatus = order.Payment.PaymentStatus,
                PaymentDate = order.Payment.PaymentDate
            }
        };
    }
}
