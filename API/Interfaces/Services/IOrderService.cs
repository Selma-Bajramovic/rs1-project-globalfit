using API.DTOs;

namespace API.Interfaces.Services;

public interface IOrderService
{
    Task<IEnumerable<OrderDto>> GetMyOrdersAsync(string userId);
    Task<OrderDto?> GetOrderByIdAsync(int id, string userId);
    Task<(OrderDto? order, string? error)> CreateOrderAsync(string userId, CreateOrderDto dto);
}