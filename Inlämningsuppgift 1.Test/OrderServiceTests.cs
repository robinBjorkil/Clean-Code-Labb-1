using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Moq;
using Inlämningsuppgift_1.Core.Services;
using Inlämningsuppgift_1.Core.Interfaces;
using Inlämningsuppgift_1.Data.Interfaces;
using Inlämningsuppgift_1.Data.Models;
using Inlämningsuppgift_1.Shared.Requests;
using Inlämningsuppgift_1.Shared.Responses;

namespace Inlämningsuppgift_1.Test;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _orderRepoMock = new Mock<IOrderRepository>();
    private readonly Mock<IProductService> _productServiceMock = new Mock<IProductService>();
    private readonly Mock<ICartService> _cartServiceMock = new Mock<ICartService>();
    private readonly OrderService _orderService;

    public OrderServiceTests()
    {
        _orderService = new OrderService(_orderRepoMock.Object, _productServiceMock.Object, _cartServiceMock.Object);
    }

    [Fact]
    public void CreateOrder_ReturnsNull_WhenProductDoesNotExist()
    {
        // Arrange
        var userId = 1;
        var requests = new[]
        {
            new CreateOrderRequest { ProductId = 10, Quantity = 2 }
        };
        _productServiceMock.Setup(s => s.GetById(10)).Returns((ProductResponse?)null);

        // Act
        var result = _orderService.CreateOrder(userId, requests);

        // Assert
        Assert.Null(result);
        _orderRepoMock.Verify(r => r.CreateOrder(It.IsAny<int>(), It.IsAny<List<OrderItem>>(), It.IsAny<decimal>()), Times.Never);
        _cartServiceMock.Verify(c => c.ClearCart(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public void CreateOrder_ReturnsNull_WhenStockIsInsufficient()
    {
        // Arrange
        var userId = 1;
        var requests = new[]
        {
            new CreateOrderRequest { ProductId = 10, Quantity = 5 }
        };
        _productServiceMock.Setup(s => s.GetById(10)).Returns(new ProductResponse
        {
            Id = 10,
            Name = "Pen",
            Price = 10m,
            Stock = 3
        });

        // Act
        var result = _orderService.CreateOrder(userId, requests);

        // Assert
        Assert.Null(result);
        _orderRepoMock.Verify(r => r.CreateOrder(It.IsAny<int>(), It.IsAny<List<OrderItem>>(), It.IsAny<decimal>()), Times.Never);
        _cartServiceMock.Verify(c => c.ClearCart(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public void CreateOrder_CreatesOrder_UpdatesProducts_ClearsCart()
    {
        // Arrange
        var userId = 1;
        var requests = new[]
        {
            new CreateOrderRequest { ProductId = 10, Quantity = 2 },
            new CreateOrderRequest { ProductId = 20, Quantity = 1 }
        };

        var product10 = new ProductResponse { Id = 10, Name = "Pen", Price = 10m, Stock = 5 };
        var product20 = new ProductResponse { Id = 20, Name = "Notebook", Price = 25m, Stock = 2 };

        _productServiceMock.Setup(s => s.GetById(10)).Returns(product10);
        _productServiceMock.Setup(s => s.GetById(20)).Returns(product20);

        _productServiceMock.Setup(s => s.UpdateProduct(It.IsAny<DecreaseProductRequest>())).Returns(true);

        var createdOrder = new Order
        {
            Id = 1,
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            Items = new List<OrderItem>
            {
                new OrderItem { ProductId = 10, ProductName = "Pen", Quantity = 2, Price = 10m },
                new OrderItem { ProductId = 20, ProductName = "Notebook", Quantity = 1, Price = 25m }
            },
            Total = 45m
        };
        _orderRepoMock.Setup(r => r.CreateOrder(userId, It.IsAny<List<OrderItem>>(), 45m)).Returns(createdOrder);

        // Act
        var result = _orderService.CreateOrder(userId, requests);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal(userId, result.UserId);
        Assert.Equal(45m, result.Total);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal(10, result.Items[0].ProductId);
        Assert.Equal(20, result.Items[1].ProductId);

        _productServiceMock.Verify(s => s.UpdateProduct(It.Is<DecreaseProductRequest>(d => d.Id == 10 && d.Stock == 3)), Times.Once);
        _productServiceMock.Verify(s => s.UpdateProduct(It.Is<DecreaseProductRequest>(d => d.Id == 20 && d.Stock == 1)), Times.Once);

        _orderRepoMock.Verify(r => r.CreateOrder(userId, It.Is<List<OrderItem>>(lst =>
            lst.Count == 2 &&
            lst[0].ProductId == 10 && lst[0].Quantity == 2 && lst[0].Price == 10m &&
            lst[1].ProductId == 20 && lst[1].Quantity == 1 && lst[1].Price == 25m
        ), 45m), Times.Once);

        _cartServiceMock.Verify(c => c.ClearCart(userId), Times.Once);
    }

    [Fact]
    public void Get_ReturnsMappedOrder_WhenExists()
    {
        // Arrange
        var order = new Order
        {
            Id = 1,
            UserId = 7,
            CreatedAt = DateTime.UtcNow,
            Total = 30m,
            Items = new List<OrderItem>
            {
                new OrderItem { ProductId = 10, ProductName = "Pen", Quantity = 2, Price = 5m },
                new OrderItem { ProductId = 20, ProductName = "Notebook", Quantity = 2, Price = 10m }
            }
        };
        _orderRepoMock.Setup(r => r.Get(1)).Returns(order);

        // Act
        var result = _orderService.Get(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(order.Id, result!.Id);
        Assert.Equal(order.UserId, result.UserId);
        Assert.Equal(order.Total, result.Total);
        Assert.Equal(order.Items.Count, result.Items.Count);
        Assert.Equal(order.Items[0].ProductId, result.Items[0].ProductId);
        Assert.Equal(order.Items[0].ProductName, result.Items[0].ProductName);
    }

    [Fact]
    public void Get_ReturnsNull_WhenNotFound()
    {
        // Arrange
        _orderRepoMock.Setup(r => r.Get(999)).Returns((Order?)null);

        // Act
        var result = _orderService.Get(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void GetForUser_ReturnsMappedOrders()
    {
        // Arrange
        var orders = new List<Order>
        {
            new Order
            {
                Id = 1,
                UserId = 7,
                CreatedAt = DateTime.UtcNow,
                Total = 20m,
                Items = new List<OrderItem> { new OrderItem { ProductId = 10, ProductName = "Pen", Quantity = 2, Price = 5m } }
            },
            new Order
            {
                Id = 2,
                UserId = 7,
                CreatedAt = DateTime.UtcNow,
                Total = 10m,
                Items = new List<OrderItem> { new OrderItem { ProductId = 30, ProductName = "Ruler", Quantity = 1, Price = 10m } }
            }
        };

        _orderRepoMock.Setup(r => r.GetForUser(7)).Returns(orders);

        // Act
        var result = _orderService.GetForUser(7).ToList();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(1, result[0].Id);
        Assert.Equal(2, result[1].Id);
        Assert.Equal(7, result[0].UserId);
        Assert.Equal(7, result[1].UserId);
        Assert.Equal(20m, result[0].Total);
        Assert.Equal(10m, result[1].Total);
        Assert.Single(result[0].Items);
        Assert.Single(result[1].Items);
        Assert.Equal(10, result[0].Items[0].ProductId);
        Assert.Equal(30, result[1].Items[0].ProductId);
    }
}
