using System.Security.Claims;
using API.Controllers;
using API.DTOs;
using API.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace API.Tests;

public class OrdersControllerTests
{
    private readonly Mock<IOrderService> _mockOrderService;
    private readonly OrdersController _controller;
    private const string TestUserId = "user-123";

    public OrdersControllerTests()
    {
        _mockOrderService = new Mock<IOrderService>();
        _controller = new OrdersController(_mockOrderService.Object);

        // Simuliramo autentificiranog korisnika s userId claim-om
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, TestUserId)
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var claimsPrincipal = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = claimsPrincipal }
        };
    }

    // ──────────────────────────────────────────────
    // GetMyOrders
    // ──────────────────────────────────────────────

    [Fact]
    public async Task GetMyOrders_ReturnsOk_WithListOfOrders()
    {
        // Arrange
        var orders = new List<OrderDto>
        {
            new OrderDto { Id = 1, Status = "Pending", TotalAmount = 150m },
            new OrderDto { Id = 2, Status = "Delivered", TotalAmount = 89.99m }
        };
        _mockOrderService
            .Setup(s => s.GetMyOrdersAsync(TestUserId))
            .ReturnsAsync(orders);

        // Act
        var result = await _controller.GetMyOrders();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedOrders = Assert.IsAssignableFrom<IEnumerable<OrderDto>>(okResult.Value);
        Assert.Equal(2, returnedOrders.Count());
    }

    [Fact]
    public async Task GetMyOrders_ReturnsEmptyList_WhenNoOrders()
    {
        // Arrange
        _mockOrderService
            .Setup(s => s.GetMyOrdersAsync(TestUserId))
            .ReturnsAsync(new List<OrderDto>());

        // Act
        var result = await _controller.GetMyOrders();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedOrders = Assert.IsAssignableFrom<IEnumerable<OrderDto>>(okResult.Value);
        Assert.Empty(returnedOrders);
    }

    // ──────────────────────────────────────────────
    // GetOrder
    // ──────────────────────────────────────────────

    [Fact]
    public async Task GetOrder_ReturnsOk_WhenOrderExists()
    {
        // Arrange
        var order = new OrderDto { Id = 1, Status = "Pending", TotalAmount = 120m };
        _mockOrderService
            .Setup(s => s.GetOrderByIdAsync(1, TestUserId))
            .ReturnsAsync(order);

        // Act
        var result = await _controller.GetOrder(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedOrder = Assert.IsType<OrderDto>(okResult.Value);
        Assert.Equal(1, returnedOrder.Id);
    }

    [Fact]
    public async Task GetOrder_ReturnsNotFound_WhenOrderDoesNotExist()
    {
        // Arrange
        _mockOrderService
            .Setup(s => s.GetOrderByIdAsync(99, TestUserId))
            .ReturnsAsync((OrderDto?)null);

        // Act
        var result = await _controller.GetOrder(99);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    // ──────────────────────────────────────────────
    // CreateOrder
    // ──────────────────────────────────────────────

    [Fact]
    public async Task CreateOrder_ReturnsCreatedAtAction_WhenSuccessful()
    {
        // Arrange
        var dto = new CreateOrderDto
        {
            FullName = "Marko Markovic",
            Address = "Sarajevska 1",
            City = "Sarajevo",
            Phone = "061-000-000",
            Items = new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto { ProductId = 1, Quantity = 2 }
            }
        };
        var createdOrder = new OrderDto { Id = 5, Status = "Pending", TotalAmount = 200m };
        _mockOrderService
            .Setup(s => s.CreateOrderAsync(TestUserId, dto))
            .ReturnsAsync((createdOrder, (string?)null));

        // Act
        var result = await _controller.CreateOrder(dto);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var returnedOrder = Assert.IsType<OrderDto>(createdResult.Value);
        Assert.Equal(5, returnedOrder.Id);
        Assert.Equal(nameof(_controller.GetOrder), createdResult.ActionName);
    }

    [Fact]
    public async Task CreateOrder_ReturnsBadRequest_WhenServiceReturnsError()
    {
        // Arrange
        var dto = new CreateOrderDto
        {
            FullName = "Test",
            Address = "Test",
            City = "Test",
            Phone = "000",
            Items = new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto { ProductId = 99, Quantity = 100 }
            }
        };
        _mockOrderService
            .Setup(s => s.CreateOrderAsync(TestUserId, dto))
            .ReturnsAsync(((OrderDto?)null, "Insufficient stock for product."));

        // Act
        var result = await _controller.CreateOrder(dto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    // ──────────────────────────────────────────────
    // CancelOrder
    // ──────────────────────────────────────────────

    [Fact]
    public async Task CancelOrder_ReturnsNoContent_WhenSuccessful()
    {
        // Arrange
        _mockOrderService
            .Setup(s => s.CancelOrderAsync(1, TestUserId))
            .ReturnsAsync((true, (string?)null));

        // Act
        var result = await _controller.CancelOrder(1);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task CancelOrder_ReturnsBadRequest_WhenOrderNotPending()
    {
        // Arrange
        _mockOrderService
            .Setup(s => s.CancelOrderAsync(1, TestUserId))
            .ReturnsAsync((false, "Only pending orders can be cancelled."));

        // Act
        var result = await _controller.CancelOrder(1);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    // ──────────────────────────────────────────────
    // AdminCancelOrder
    // ──────────────────────────────────────────────

    [Fact]
    public async Task AdminCancelOrder_ReturnsNoContent_WhenSuccessful()
    {
        // Arrange
        _mockOrderService
            .Setup(s => s.AdminCancelOrderAsync(3))
            .ReturnsAsync((true, (string?)null));

        // Act
        var result = await _controller.AdminCancelOrder(3);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task AdminCancelOrder_ReturnsBadRequest_WhenOrderIsDelivered()
    {
        // Arrange
        _mockOrderService
            .Setup(s => s.AdminCancelOrderAsync(3))
            .ReturnsAsync((false, "Cannot cancel a delivered order."));

        // Act
        var result = await _controller.AdminCancelOrder(3);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }
}
