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

    public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
    {
        return await orderRepository.GetAllOrdersAsync();
    }

    public async Task<OrderDto?> GetOrderByIdAsync(int id, string userId)
    {
        return await orderRepository.GetOrderByIdAsync(id, userId);
    }

    public async Task<(bool success, string? error)> CancelOrderAsync(int id, string userId)
    {
        var order = await context.Orders
            .FirstOrDefaultAsync(o => o.Id == id && o.AppUserId == userId);

        if (order == null) return (false, "Order not found.");
        if (order.Status != "Pending")
            return (false, "Only pending orders can be cancelled.");

        var items = await context.OrderItems
            .Where(i => i.OrderId == id)
            .ToListAsync();

        foreach (var item in items)
        {
            var product = await context.Products.FindAsync(item.ProductId);
            if (product != null) product.Stock += item.Quantity;
        }

        order.Status = "Cancelled";
        await context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool success, string? error)> AdminCancelOrderAsync(int id)
    {
        var order = await context.Orders
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return (false, "Order not found.");
        if (order.Status == "Cancelled")
            return (false, "Order is already cancelled.");
        if (order.Status == "Delivered")
            return (false, "Delivered orders cannot be cancelled.");

        var items = await context.OrderItems
            .Where(i => i.OrderId == id)
            .ToListAsync();

        foreach (var item in items)
        {
            var product = await context.Products.FindAsync(item.ProductId);
            if (product != null) product.Stock += item.Quantity;
        }

        order.Status = "Cancelled";
        await context.SaveChangesAsync();
        return (true, null);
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