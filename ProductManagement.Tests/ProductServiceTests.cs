
using Xunit;
using Moq;
using Application.Services;
using Application.Interfaces;
using Application.DTOs;
using Domain.Entities;
using Microsoft.Extensions.Logging;

namespace ProductManagement.Tests;

public class ProductServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly ProductService _productService;

    public ProductServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _productRepositoryMock = new Mock<IProductRepository>();

        _unitOfWorkMock
            .Setup(x => x.Products)
            .Returns(_productRepositoryMock.Object);

        // Mock Logger
        var loggerMock = new Mock<ILogger<ProductService>>();

        // Create ProductService with UnitOfWork and Logger
        _productService = new ProductService(
            _unitOfWorkMock.Object,
            loggerMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsProducts()
    {
        var products = new List<Product>
        {
            new Product
            {
                Id = 1,
                ProductName = "Laptop",
                CreatedBy = "Admin",
                CreatedOn = DateTime.UtcNow
            }
        };

        _productRepositoryMock
            .Setup(x => x.GetAllAsync(1, 10))
            .ReturnsAsync(products);

        var result = await _productService.GetAllAsync(1, 10);

        Assert.Single(result);
        Assert.Equal("Laptop", result[0].ProductName);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsProduct()
    {
        var product = new Product
        {
            Id = 1,
            ProductName = "Mobile",
            CreatedBy = "Admin",
            CreatedOn = DateTime.UtcNow
        };

        _productRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(product);

        var result = await _productService.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Mobile", result.ProductName);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenProductNotFound()
    {
        _productRepositoryMock
            .Setup(x => x.GetByIdAsync(99))
            .ReturnsAsync((Product?)null);

        var result = await _productService.GetByIdAsync(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_CreatesProduct()
    {
        var dto = new CreateProductDto
        {
            ProductName = "Keyboard",
            CreatedBy = "Admin"
        };

        _productRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Product>()))
            .Callback<Product>(p => p.Id = 5)
            .Returns(Task.CompletedTask);

        _productRepositoryMock
            .Setup(x => x.GetByIdAsync(5))
            .ReturnsAsync(new Product
            {
                Id = 5,
                ProductName = "Keyboard",
                CreatedBy = "Admin",
                CreatedOn = DateTime.UtcNow
            });

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        var result = await _productService.CreateAsync(dto);

        Assert.Equal("Keyboard", result.ProductName);

        _productRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Product>()), Times.Once);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsTrue_WhenProductExists()
    {
        var product = new Product
        {
            Id = 1,
            ProductName = "Laptop",
            CreatedBy = "Admin",
            CreatedOn = DateTime.UtcNow
        };

        var dto = new UpdateProductDto
        {
            ProductName = "Updated Laptop",
            ModifiedBy = "Admin"
        };

        _productRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(product);

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        var result = await _productService.UpdateAsync(1, dto);

        Assert.True(result);
        Assert.Equal("Updated Laptop", product.ProductName);

        _productRepositoryMock.Verify(
            x => x.Update(product), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsTrue_WhenProductExists()
    {
        var product = new Product
        {
            Id = 1,
            ProductName = "Laptop",
            CreatedBy = "Admin",
            CreatedOn = DateTime.UtcNow
        };

        _productRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(product);

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        var result = await _productService.DeleteAsync(1);

        Assert.True(result);

        _productRepositoryMock.Verify(
            x => x.Delete(product), Times.Once);
    }
}
