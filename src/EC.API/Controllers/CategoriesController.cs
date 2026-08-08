using EC.Application.Common.Models;
using EC.Application.Features.Categories.DTOs;
using EC.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EC.API.Controllers;

[Authorize(Roles = "SuperAdmin,Admin")]
public class CategoriesController : BaseApiController
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(
        ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var categories =
            await _categoryService.GetAllAsync(
                cancellationToken);

        return Ok(new ApiResponse<
            IReadOnlyList<CategoryResponseDto>>
        {
            Success = true,
            Message = "Categories retrieved successfully.",
            Data = categories
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var category =
            await _categoryService.GetByIdAsync(
                id,
                cancellationToken);

        if (category == null)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Category not found."
            });
        }

        return Ok(new ApiResponse<CategoryResponseDto>
        {
            Success = true,
            Message = "Category retrieved successfully.",
            Data = category
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateCategoryRequestDto request,
        CancellationToken cancellationToken)
    {
        var categoryId =
            await _categoryService.CreateAsync(
                request,
                cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = categoryId },
            new ApiResponse<int>
            {
                Success = true,
                Message = "Category created successfully.",
                Data = categoryId
            });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateCategoryRequestDto request,
        CancellationToken cancellationToken)
    {
        await _categoryService.UpdateAsync(
            id,
            request,
            cancellationToken);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Category updated successfully."
        });
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await _categoryService.DeleteAsync(
            id,
            cancellationToken);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Category deleted successfully."
        });
    }

    [HttpPost("{id:int}/image")]
    public async Task<IActionResult> UploadImage(
        int id,
        IFormFile image,
        CancellationToken cancellationToken)
    {
        if (image == null || image.Length == 0)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Image is required."
            });
        }

        await using var stream =
            image.OpenReadStream();

        var imageUrl =
            await _categoryService.UploadImageAsync(
                id,
                stream,
                image.FileName,
                image.ContentType,
                cancellationToken);

        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "Category image uploaded successfully.",
            Data = imageUrl
        });
    }

    [HttpDelete("{id:int}/image")]
    public async Task<IActionResult> DeleteImage(
        int id,
        CancellationToken cancellationToken)
    {
        await _categoryService.DeleteImageAsync(
            id,
            cancellationToken);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Category image deleted successfully."
        });
    }
}
