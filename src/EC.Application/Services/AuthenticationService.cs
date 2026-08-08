using AutoMapper;
using EC.Application.Common.Exceptions;
using EC.Application.Features.Authentication.DTOs;
using EC.Application.Interfaces;
using EC.Application.Interfaces.Repositories;
using EC.Application.Interfaces.Services;
using EC.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EC.Application.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<AuthenticationService> _logger;

    public AuthenticationService(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        IJwtService jwtService,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<AuthenticationService> logger)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task RegisterAsync(RegisterRequestDto request)
    {
        _logger.LogInformation(
            "Registration attempt for email: {Email}.",
            request.Email);

        // Check whether email already exists
        if (await _userRepository.ExistsByEmailAsync(request.Email))
        {
            _logger.LogWarning(
                "Registration failed. Email already exists: {Email}.",
                request.Email);

            throw new BadRequestException("Email already exists.");
        }

        // Validate role
        var role = await _roleRepository.GetByIdAsync(request.RoleId);

        if (role == null)
        {
            _logger.LogWarning(
                "Registration failed. Role not found. RoleId: {RoleId}, Email: {Email}.",
                request.RoleId,
                request.Email);

            throw new NotFoundException("Role not found.");
        }

        var user = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,

            // Never log password or password hash
            PasswordHash = _passwordHasher.HashPassword(request.Password),

            RoleId = request.RoleId,
            IsActive = true,
            EmailVerified = false
        };

        await _userRepository.AddAsync(user);

        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "User registered successfully. UserId: {UserId}, Email: {Email}, RoleId: {RoleId}.",
            user.UserId,
            user.Email,
            user.RoleId);
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
    {
        _logger.LogInformation(
            "Login attempt for email: {Email}.",
            request.Email);

        var user = await _userRepository.GetByEmailAsync(request.Email);

        if (user == null)
        {
            _logger.LogWarning(
                "Login failed. User not found for email: {Email}.",
                request.Email);

            throw new UnauthorizedException(
                "Invalid email or password.");
        }

        if (!_passwordHasher.VerifyPassword(
                request.Password,
                user.PasswordHash))
        {
            _logger.LogWarning(
                "Login failed. Invalid password for UserId: {UserId}.",
                user.UserId);

            throw new UnauthorizedException(
                "Invalid email or password.");
        }

        user.LastLoginOn = DateTime.UtcNow;

        var accessToken = _jwtService.GenerateAccessToken(user);

        var refreshToken = _jwtService.GenerateRefreshToken();

        await _refreshTokenRepository.AddAsync(new RefreshToken
        {
            UserId = user.UserId,
            Token = refreshToken,
            ExpiryDate = DateTime.UtcNow.AddDays(7),
            IsRevoked = false
        });

        _userRepository.Update(user);

        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "Login successful. UserId: {UserId}, Email: {Email}, Role: {Role}.",
            user.UserId,
            user.Email,
            user.Role.Name);

        return new LoginResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(30),
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Role = user.Role.Name
        };
    }

    public async Task LogoutAsync(int userId)
    {
        _logger.LogInformation(
            "Logout requested for UserId: {UserId}.",
            userId);

        await _refreshTokenRepository.RevokeAllByUserIdAsync(userId);

        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "Logout successful. All refresh tokens revoked for UserId: {UserId}.",
            userId);
    }

    public async Task<LoginResponseDto> RefreshTokenAsync(
        string refreshToken)
    {
        // Never log the actual refresh token
        _logger.LogInformation(
            "Refresh token request received.");

        var token = await _refreshTokenRepository
            .GetByTokenAsync(refreshToken);

        if (token == null)
        {
            _logger.LogWarning(
                "Refresh token request failed. Token was not found.");

            throw new UnauthorizedException(
                "Invalid refresh token.");
        }

        if (token.ExpiryDate <= DateTime.UtcNow)
        {
            _logger.LogWarning(
                "Refresh token expired. UserId: {UserId}, ExpiryDate: {ExpiryDate}.",
                token.UserId,
                token.ExpiryDate);

            throw new UnauthorizedException(
                "Refresh token expired.");
        }

        if (token.IsRevoked)
        {
            _logger.LogWarning(
                "Refresh token request failed. Token has already been revoked. UserId: {UserId}.",
                token.UserId);

            throw new UnauthorizedException(
                "Refresh token has been revoked.");
        }

        // Revoke old refresh token
        token.IsRevoked = true;

        var newAccessToken =
            _jwtService.GenerateAccessToken(token.User);

        var newRefreshToken =
            _jwtService.GenerateRefreshToken();

        await _refreshTokenRepository.AddAsync(new RefreshToken
        {
            UserId = token.UserId,
            Token = newRefreshToken,
            ExpiryDate = DateTime.UtcNow.AddDays(7),
            IsRevoked = false
        });

        _refreshTokenRepository.Update(token);

        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "Refresh token successfully rotated. UserId: {UserId}.",
            token.UserId);

        return new LoginResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(30),
            FirstName = token.User.FirstName,
            LastName = token.User.LastName,
            Email = token.User.Email,
            Role = token.User.Role.Name
        };
    }
}
