using API.DTOs;
using API.Entities;

namespace API.Interfaces.Repositories;

public interface IOrderRepository
{
    Task<IEnumerable<OrderDto>> GetOrdersByUserAsync(string userId);
    Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
    Task<OrderDto?> GetOrderByIdAsync(int id, string userId);
    Task AddOrderAsync(Order order);
    Task<bool> SaveAllAsync();
}