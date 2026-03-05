using API.DTOs;
using API.Entities;
using API.Interfaces.Repositories;
using API.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using API.Data;

namespace API.Services;

public class OrderService(IOrderRepository orderRepository, AppDbContext context) : IOrderService
{
    private const decimal DeliveryFee = 5.00m;
    private const decimal FreeDeliveryThreshold = 100.00m;

    public async Task<IEnumerable<OrderDto>> GetMyOrdersAsync(string userId)
    {
        return await orderRepository.GetOrdersByUserAsync(userId);
    }

    public async Task<OrderDto?> GetOrderByIdAsync(int id, string userId)
    {
        return await orderRepository.GetOrderByIdAsync(id, userId);
    }

    public async Task<(OrderDto? order, string? error)> CreateOrderAsync(string userId, CreateOrderDto dto)
    {
        if (dto.Items == null || dto.Items.Count == 0)
            return (null, "Order must contain at least one item.");

        var orderItems = new List<OrderItem>();
        decimal subtotal = 0;

        foreach (var item in dto.Items)
        {
            var product = await context.Products.FindAsync(item.ProductId);
            if (product == null)
                return (null, $"Product with id {item.ProductId} does not exist.");
            if (!product.IsAvailable)
                return (null, $"Product '{product.Name}' is not available.");
            if (product.Stock < item.Quantity)
                return (null, $"Not enough stock for '{product.Name}'. Available: {product.Stock}.");

            orderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = item.Quantity
            });

            subtotal += product.Price * item.Quantity;
            product.Stock -= item.Quantity;
        }

        var deliveryFee = subtotal >= FreeDeliveryThreshold ? 0 : DeliveryFee;

        var order = new Order
        {
            AppUserId = userId,
            FullName = dto.FullName,
            Address = dto.Address,
            City = dto.City,
            Phone = dto.Phone,
            DeliveryNote = dto.DeliveryNote,
            TotalAmount = subtotal + deliveryFee,
            DeliveryFee = deliveryFee,
            Status = "Pending",
            Items = orderItems
        };

        await orderRepository.AddOrderAsync(order);
        await orderRepository.SaveAllAsync();

        return (await orderRepository.GetOrderByIdAsync(order.Id, userId), null);
    }
}