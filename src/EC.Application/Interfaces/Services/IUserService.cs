using EC.Application.Features.Users.DTOs;

namespace EC.Application.Interfaces.Services;

public interface IUserService
{
    Task<IEnumerable<UserListResponseDto>> GetAllAsync();

    Task<UserDetailsResponseDto?> GetByIdAsync(int userId);

    Task<int> CreateAsync(CreateUserRequestDto request);

    Task UpdateAsync(int userId, UpdateUserRequestDto request);

    Task DeleteAsync(int userId);
}
