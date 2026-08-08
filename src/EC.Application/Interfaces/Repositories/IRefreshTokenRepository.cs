using EC.Domain.Entities;

namespace EC.Application.Interfaces.Repositories;

public interface IRefreshTokenRepository
{
    Task AddAsync(RefreshToken refreshToken);

    Task<RefreshToken?> GetByTokenAsync(string token);

    Task RevokeAllByUserIdAsync(int userId);

    void Update(RefreshToken refreshToken);
}
