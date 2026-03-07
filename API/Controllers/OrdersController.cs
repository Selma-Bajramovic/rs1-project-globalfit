using API.DTOs;
using API.Extensions;
using API.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Authorize]
public class OrdersController(IOrderService orderService) : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetMyOrders()
    {
        var userId = User.GetUserId();
        var orders = await orderService.GetMyOrdersAsync(userId);
        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDto>> GetOrder(int id)
    {
        var userId = User.GetUserId();
        var order = await orderService.GetOrderByIdAsync(id, userId);
        if (order == null) return NotFound();
        return Ok(order);
    }

    [HttpPost]
    public async Task<ActionResult<OrderDto>> CreateOrder(CreateOrderDto dto)
    {
        var userId = User.GetUserId();
        var (order, error) = await orderService.CreateOrderAsync(userId, dto);
        if (error != null) return BadRequest(new { error });
        return CreatedAtAction(nameof(GetOrder), new { id = order!.Id }, order);
    }

    [HttpPatch("{id}/cancel")]
    public async Task<IActionResult> CancelOrder(int id)
    {
        var userId = User.GetUserId();
        var (success, error) = await orderService.CancelOrderAsync(id, userId);
        if (!success) return BadRequest(new { error });
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("all")]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetAllOrders()
    {
        var orders = await orderService.GetAllOrdersAsync();
        return Ok(orders);
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id}/admin-cancel")]
    public async Task<IActionResult> AdminCancelOrder(int id)
    {
        var (success, error) = await orderService.AdminCancelOrderAsync(id);
        if (!success) return BadRequest(new { error });
        return NoContent();
    }
}