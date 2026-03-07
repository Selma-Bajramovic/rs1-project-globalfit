using API.DTOs;

namespace API.Interfaces.Services;

public interface IOrderService
{
    Task<IEnumerable<OrderDto>> GetMyOrdersAsync(string userId);
    Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
    Task<OrderDto?> GetOrderByIdAsync(int id, string userId);
    Task<(OrderDto? order, string? error)> CreateOrderAsync(string userId, CreateOrderDto dto);
    Task<(bool success, string? error)> CancelOrderAsync(int id, string userId);
    Task<(bool success, string? error)> AdminCancelOrderAsync(int id);
}