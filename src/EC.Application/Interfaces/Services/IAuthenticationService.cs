using EC.Application.Features.Authentication.DTOs;

namespace EC.Application.Interfaces.Services;

public interface IAuthenticationService
{
    Task RegisterAsync(RegisterRequestDto request);

    Task<LoginResponseDto> LoginAsync(LoginRequestDto request);

    Task LogoutAsync(int userId);

    Task<LoginResponseDto> RefreshTokenAsync(string refreshToken);
}
