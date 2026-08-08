using EC.Application.Common.Models;
using EC.Application.Features.Users.DTOs;
using EC.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EC.API.Controllers;

[Authorize]
public class UsersController : BaseApiController
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _userService.GetAllAsync();

        return Ok(new ApiResponse<IEnumerable<UserListResponseDto>>
        {
            Success = true,
            Message = "Users retrieved successfully.",
            Data = users
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetUser(int id)
    {
        var user = await _userService.GetByIdAsync(id);

        return Ok(new ApiResponse<UserDetailsResponseDto>
        {
            Success = true,
            Message = "User retrieved successfully.",
            Data = user
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserRequestDto request)
    {
        var id = await _userService.CreateAsync(request);

        return Ok(new ApiResponse<int>
        {
            Success = true,
            Message = "User created successfully.",
            Data = id
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateUserRequestDto request)
    {
        await _userService.UpdateAsync(id, request);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "User updated successfully."
        });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _userService.DeleteAsync(id);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "User deleted successfully."
        });
    }
}
