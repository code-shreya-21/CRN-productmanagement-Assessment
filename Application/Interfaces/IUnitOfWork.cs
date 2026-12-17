
using Application.Interfaces;

namespace Application.Interfaces;

public interface IUnitOfWork
{
    IProductRepository Products { get; }

    Task<int> SaveChangesAsync();
}
