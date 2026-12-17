using Domain.Entities;

namespace Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);

    Task AddAsync(User user);

    Task<User?> GetByRefreshTokenAsync(string refreshToken);

    Task UpdateAsync(User user);
}