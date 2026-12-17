
using Application.DTOs;

namespace Application.Interfaces;

public interface IAuthService
{
    Task<string> RegisterAsync(RegisterDto dto);

    Task<AuthResponseDto?> LoginAsync(LoginDto dto);

    Task<AuthResponseDto?> RefreshTokenAsync(string refreshToken);

    Task<bool> LogoutAsync(string refreshToken);
}
