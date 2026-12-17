
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ProductService> _logger;

    public ProductService(
        IUnitOfWork unitOfWork,
        ILogger<ProductService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    // GET ALL PRODUCTS WITH PAGINATION
    public async Task<List<ProductDto>> GetAllAsync(int pageNumber, int pageSize)
    {
        _logger.LogInformation(
            "Fetching products. PageNumber: {PageNumber}, PageSize: {PageSize}",
            pageNumber, pageSize);

        var products = await _unitOfWork.Products.GetAllAsync(pageNumber, pageSize);

        _logger.LogInformation(
            "Successfully fetched {ProductCount} products",
            products.Count);

        return products.Select(p => new ProductDto
        {
            Id = p.Id,
            ProductName = p.ProductName,
            CreatedBy = p.CreatedBy,
            CreatedOn = p.CreatedOn,
            ModifiedBy = p.ModifiedBy,
            ModifiedOn = p.ModifiedOn
        }).ToList();
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        _logger.LogInformation("Fetching product with ID: {ProductId}", id);

        var p = await _unitOfWork.Products.GetByIdAsync(id);

        if (p == null)
        {
            _logger.LogWarning("Product not found. ID: {ProductId}", id);
            return null;
        }

        return new ProductDto
        {
            Id = p.Id,
            ProductName = p.ProductName,
            CreatedBy = p.CreatedBy,
            CreatedOn = p.CreatedOn,
            ModifiedBy = p.ModifiedBy,
            ModifiedOn = p.ModifiedOn
        };
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        _logger.LogInformation(
            "Creating product. ProductName: {ProductName}, CreatedBy: {CreatedBy}",
            dto.ProductName, dto.CreatedBy);

        var product = new Product
        {
            ProductName = dto.ProductName,
            CreatedBy = dto.CreatedBy,
            CreatedOn = DateTime.UtcNow
        };

        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "Product created successfully. ProductId: {ProductId}",
            product.Id);

        return (await GetByIdAsync(product.Id))!;
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductDto dto)
    {
        _logger.LogInformation("Updating product. ProductId: {ProductId}", id);

        var product = await _unitOfWork.Products.GetByIdAsync(id);

        if (product == null)
        {
            _logger.LogWarning("Cannot update. Product not found. ID: {ProductId}", id);
            return false;
        }

        product.ProductName = dto.ProductName;
        product.ModifiedBy = dto.ModifiedBy;
        product.ModifiedOn = DateTime.UtcNow;

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "Product updated successfully. ProductId: {ProductId}", id);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        _logger.LogInformation("Deleting product. ProductId: {ProductId}", id);

        var product = await _unitOfWork.Products.GetByIdAsync(id);

        if (product == null)
        {
            _logger.LogWarning("Cannot delete. Product not found. ID: {ProductId}", id);
            return false;
        }

        _unitOfWork.Products.Delete(product);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "Product deleted successfully. ProductId: {ProductId}", id);

        return true;
    }
}
