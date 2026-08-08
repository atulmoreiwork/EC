using AutoMapper;
using EC.Application.Common.Exceptions;
using EC.Application.Features.Users.DTOs;
using EC.Application.Interfaces;
using EC.Application.Interfaces.Repositories;
using EC.Application.Interfaces.Services;
using EC.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EC.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<UserService> _logger;

    public UserService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<UserListResponseDto>> GetAllAsync()
    {
        _logger.LogInformation("Getting all users.");

        var users = await _userRepository.GetAllAsync();

        var result = _mapper.Map<IEnumerable<UserListResponseDto>>(users);

        _logger.LogInformation(
            "Successfully retrieved {UserCount} users.",
            result.Count());

        return result;
    }

    public async Task<UserDetailsResponseDto?> GetByIdAsync(int userId)
    {
        _logger.LogInformation(
            "Getting user with UserId: {UserId}.",
            userId);

        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
        {
            _logger.LogWarning(
                "User with UserId: {UserId} was not found.",
                userId);

            return null;
        }

        _logger.LogInformation(
            "User with UserId: {UserId} retrieved successfully.",
            userId);

        return _mapper.Map<UserDetailsResponseDto>(user);
    }

    public async Task<int> CreateAsync(CreateUserRequestDto request)
    {
        _logger.LogInformation(
            "Creating new user with email: {Email}.",
            request.Email);

        if (await _userRepository.ExistsByEmailAsync(request.Email))
        {
            _logger.LogWarning(
                "User creation failed. Email already exists: {Email}.",
                request.Email);

            throw new Exception("Email already exists.");
        }

        var user = _mapper.Map<User>(request);

        // Never log the password or password hash
        user.PasswordHash = _passwordHasher.HashPassword(request.Password);

        await _userRepository.AddAsync(user);

        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "User created successfully. UserId: {UserId}, Email: {Email}.",
            user.UserId,
            request.Email);

        return user.UserId;
    }

    public async Task UpdateAsync(
        int userId,
        UpdateUserRequestDto request)
    {
        _logger.LogInformation(
            "Updating user with UserId: {UserId}.",
            userId);

        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
        {
            _logger.LogWarning(
                "User update failed. User with UserId: {UserId} was not found.",
                userId);

            throw new Exception("User not found.");
        }

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.PhoneNumber = request.PhoneNumber;
        user.RoleId = request.RoleId;
        user.IsActive = request.IsActive;

        _userRepository.Update(user);

        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "User with UserId: {UserId} updated successfully.",
            userId);
    }

    public async Task DeleteAsync(int userId)
    {
        _logger.LogInformation(
            "Deactivating user with UserId: {UserId}.",
            userId);

        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
        {
            _logger.LogWarning(
                "User deletion failed. User with UserId: {UserId} was not found.",
                userId);

            throw new NotFoundException("User not found.");
        }

        // Soft delete
        user.IsActive = false;

        _userRepository.Update(user);

        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "User with UserId: {UserId} deactivated successfully.",
            userId);
    }
}
