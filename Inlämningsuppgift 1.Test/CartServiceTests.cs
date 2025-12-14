using Moq;
using Inlämningsuppgift_1.Core.Services;
using Inlämningsuppgift_1.Data.Interfaces;
using Inlämningsuppgift_1.Data.Models;
using Inlämningsuppgift_1.Shared.Responses;

namespace Inlämningsuppgift_1.Test;

public class CartServiceTests
{
    private readonly Mock<ICartItemRepository> _repoMock = new Mock<ICartItemRepository>();
    private readonly CartService _cartService;

    public CartServiceTests()
    {
        _cartService = new CartService(_repoMock.Object);
    }

    [Fact]
    public void AddToCart_ReturnsMappedResponse()
    {
        // Arrange
        var userId = 1;
        var productId = 100;
        var quantity = 3;

        _repoMock.Setup(r => r.AddToCart(userId, productId, quantity))
            .Returns(new CartItem { ProductId = productId, Quantity = quantity });

        // Act
        var result = _cartService.AddToCart(userId, productId, quantity);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(productId, result.ProductId);
        Assert.Equal(quantity, result.Quantity);
    }

    [Fact]
    public void GetCartForUser_ReturnsMappedItems()
    {
        // Arrange
        var userId = 1;
        _repoMock.Setup(r => r.GetCartForUser(userId))
            .Returns(new List<CartItem>
            {
                new CartItem { ProductId = 100, Quantity = 2 },
                new CartItem { ProductId = 200, Quantity = 5 }
            });

        // Act
        var result = _cartService.GetCartForUser(userId).ToList();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(100, result[0].ProductId);
        Assert.Equal(2, result[0].Quantity);
        Assert.Equal(200, result[1].ProductId);
        Assert.Equal(5, result[1].Quantity);
    }

    [Fact]
    public void GetCartForUser_ReturnsEmpty_WhenNoItems()
    {
        // Arrange
        var userId = 2;
        _repoMock.Setup(r => r.GetCartForUser(userId))
            .Returns(new List<CartItem>());

        // Act
        var result = _cartService.GetCartForUser(userId).ToList();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void RemoveFromCart_CallsRepository()
    {
        // Arrange
        var userId = 1;
        var productId = 100;

        // Act
        _cartService.RemoveFromCart(userId, productId);

        // Assert
        _repoMock.Verify(r => r.RemoveFromCart(userId, productId), Times.Once);
    }

    [Fact]
    public void ClearCart_CallsRepository()
    {
        // Arrange
        var userId = 1;

        // Act
        _cartService.ClearCart(userId);

        // Assert
        _repoMock.Verify(r => r.ClearCart(userId), Times.Once);
    }
}
