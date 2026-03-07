using API.Data;
using API.DTOs;
using API.Entities;
using API.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace API.Data.Repositories;

public class OrderRepository(AppDbContext context) : IOrderRepository
{
    public async Task<IEnumerable<OrderDto>> GetOrdersByUserAsync(string userId)
    {
        return await context.Orders
            .Where(o => o.AppUserId == userId)
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAtUtc)
            .Select(o => MapToDto(o))
            .ToListAsync();
    }

    public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
    {
        return await context.Orders
            .Include(o => o.Items)
            .Include(o => o.User)
            .OrderByDescending(o => o.CreatedAtUtc)
            .Select(o => MapToDto(o))
            .ToListAsync();
    }

    public async Task<OrderDto?> GetOrderByIdAsync(int id, string userId)
    {
        var order = await context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id && o.AppUserId == userId);

        return order == null ? null : MapToDto(order);
    }

    public async Task AddOrderAsync(Order order)
    {
        await context.Orders.AddAsync(order);
    }

    public async Task<bool> SaveAllAsync()
    {
        return await context.SaveChangesAsync() > 0;
    }

    private static OrderDto MapToDto(Order o) => new()
    {
        Id = o.Id,
        FullName = o.FullName,
        Address = o.Address,
        City = o.City,
        Phone = o.Phone,
        DeliveryNote = o.DeliveryNote,
        TotalAmount = o.TotalAmount,
        DeliveryFee = o.DeliveryFee,
        Status = o.Status,
        CreatedAtUtc = o.CreatedAtUtc,
        Items = o.Items.Select(i => new OrderItemDto
        {
            Id = i.Id,
            ProductId = i.ProductId,
            ProductName = i.ProductName,
            UnitPrice = i.UnitPrice,
            Quantity = i.Quantity,
            Subtotal = i.UnitPrice * i.Quantity
        }).ToList()
    };
}