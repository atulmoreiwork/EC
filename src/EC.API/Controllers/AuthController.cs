using EC.Application.Common.Models;
using EC.Application.Features.Authentication.DTOs;
using EC.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace EC.API.Controllers;

public class AuthController : BaseApiController
{
    private readonly IAuthenticationService _authenticationService;

    public AuthController(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequestDto request)
    {
        await _authenticationService.RegisterAsync(request);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "User registered successfully."
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto request)
    {
        var response = await _authenticationService.LoginAsync(request);

        return Ok(new ApiResponse<LoginResponseDto>
        {
            Success = true,
            Message = "Login successful.",
            Data = response
        });
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken(string refreshToken)
    {
        var response = await _authenticationService.RefreshTokenAsync(refreshToken);

        return Ok(new ApiResponse<LoginResponseDto>
        {
            Success = true,
            Message = "Token refreshed successfully.",
            Data = response
        });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(int userId)
    {
        await _authenticationService.LogoutAsync(userId);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Logout successful."
        });
    }
}
