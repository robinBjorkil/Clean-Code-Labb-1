using Inlämningsuppgift_1.Core.Services;
using Inlämningsuppgift_1.Data.Interfaces;
using Inlämningsuppgift_1.Data.Models;
using Inlämningsuppgift_1.Shared.Requests;
using Moq;

namespace Inlämningsuppgift_1.Test;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repoMock = new Mock<IProductRepository>();
    private readonly ProductService _productService;

    public ProductServiceTests()
    {

        _productService = new ProductService(_repoMock.Object);
    }

    [Fact]
    public void GetAll_ReturnsProductsFromRepository()
    {
        // Arrange
        _repoMock.Setup(r => r.GetAll()).Returns(new List<Product>
        {
            new Product { Id = 1, Name = "Pen", Price = 10, Stock = 10 },
            new Product { Id = 2, Name = "computer", Price = 20, Stock = 20 },
            new Product { Id = 3, Name = "robin mug", Price = 2000, Stock = 30 },
            new Product { Id = 4, Name = "ithogskolan merch", Price = 55, Stock = 50 }
        });

        // Act
        var result = _productService.GetAll().ToList();

        // Assert
        Assert.Equal(1, result[0].Id);
        Assert.Equal("computer", result[1].Name);
        Assert.Equal(2000, result[2].Price);
        Assert.Equal(50, result[3].Stock);
    }

    [Fact]
    public void GettAll_ReturnsEmptyList_WhenNoProductsExist()
    {
        // Arrange
        _repoMock.Setup(r => r.GetAll()).Returns(new List<Product>());

        // Act
        var result = _productService.GetAll().ToList();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void GetById_ReturnsProduct_WhenProductExists()
    {
        // Arrange
        _repoMock.Setup(r => r.GetById(1)).Returns(new Product
        {
            Id = 1,
            Name = "Pen",
            Price = 10,
            Stock = 10
        });
        // Act
        var result = _productService.GetById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Pen", result.Name);
        Assert.Equal(10, result.Price);
        Assert.Equal(10, result.Stock);
    }

    [Fact]
    public void GetById_ReturnsNull_WhenProductDoesNotExist()
    {
        // Arrange
        _repoMock.Setup(r => r.GetById(99)).Returns((Product?)null);

        // Act
        var result = _productService.GetById(99);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Create_AddsProductToRepository()
    {
        // Arrange
        _repoMock.Setup(r => r.Create("Pen", 10, 10)).Returns(new Product
        {
            Id = 1,
            Name = "Pen",
            Price = 10,
            Stock = 10
        });

        // Act
        var result = _productService.Create("Pen", 10, 10);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Pen", result.Name);
        Assert.Equal(10, result.Price);
        Assert.Equal(10, result.Stock);
    }

    [Fact]
    public void Search_ReturnsMatchingProducts()
    {
        // Arrange
        _repoMock.Setup(r => r.Search("pen")).Returns(new List<Product>
        {
            new Product { Id = 1, Name = "Pen", Price = 10, Stock = 10 },
            new Product { Id = 5, Name = "Pencil", Price = 5, Stock = 15 }
        });

        // Act
        var result = _productService.Search("pen").ToList();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Pen", result[0].Name);
        Assert.Equal("Pencil", result[1].Name);
    }

    [Fact]
    public void Search_ReturnsAllProductsWhenQueryIsNullOrEmpty()
    {
        // Arrange
        _repoMock.Setup(r => r.Search(null)).Returns(new List<Product>
        {
            new Product { Id = 1, Name = "Pen", Price = 10, Stock = 10 },
            new Product { Id = 2, Name = "computer", Price = 20, Stock = 20 },
            new Product { Id = 3, Name = "robin mug", Price = 2000, Stock = 30 },
            new Product { Id = 4, Name = "ithogskolan merch", Price = 55, Stock = 50 }
        });

        // Act
        var result = _productService.Search(null).ToList();

        // Assert
        Assert.Equal(4, result.Count);
    }

    [Fact]
    public void IncreaseStock_UpdatesStockInRepository()
    {
        // Arrange
        var productId = 1;
        var initialStock = 10;
        var quantityToIncrease = 5;
        var product = new Product
        {
            Id = productId,
            Name = "Pen",
            Price = 10,
            Stock = initialStock
        };

        _repoMock.Setup(r => r.GetById(productId)).Returns(() => product);
        _repoMock.Setup(r => r.IncreaseStock(productId, quantityToIncrease))
            .Callback(() => product.Stock += quantityToIncrease)
            .Returns(true);

        // Act
        var result = _productService.IncreaseStock(productId, quantityToIncrease);
        var updatedProduct = _productService.GetById(productId);

        // Assert
        Assert.True(result);
        Assert.Equal(initialStock + quantityToIncrease, updatedProduct!.Stock);
    }

    [Fact]
    public void UpdateProduct_UpdatesProductInRepositoryReturnsTrue()
    {
        // Arrange
        var productRequest = new DecreaseProductRequest
        {
            Id = 1,
            Name = "Pen",
            Price = 10,
            Stock = 15
        };
        _repoMock.Setup(r => r.UpdateProduct(productRequest)).Returns(true);

        // Act
        var isUpdatedProduct = _productService.UpdateProduct(productRequest);

        // Assert
        Assert.True(isUpdatedProduct);
    }
}
