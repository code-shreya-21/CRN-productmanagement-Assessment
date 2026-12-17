
using Domain.Entities;

namespace Application.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync(int pageNumber, int pageSize);

    Task<Product?> GetByIdAsync(int id);

    Task AddAsync(Product product);

    void Update(Product product);

    void Delete(Product product);
}
