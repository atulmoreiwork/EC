using EC.Domain.Entities;

namespace EC.Application.Interfaces.Services;

public interface IJwtService
{
    string GenerateAccessToken(User user);

    string GenerateRefreshToken();
}
