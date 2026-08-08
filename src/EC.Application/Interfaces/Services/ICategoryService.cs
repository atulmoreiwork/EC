using EC.Application.Features.Categories.DTOs;

namespace EC.Application.Interfaces.Services;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<CategoryResponseDto?> GetByIdAsync(
        int categoryId,
        CancellationToken cancellationToken = default);

    Task<int> CreateAsync(
        CreateCategoryRequestDto request,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        int categoryId,
        UpdateCategoryRequestDto request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        int categoryId,
        CancellationToken cancellationToken = default);

    Task<string> UploadImageAsync(
        int categoryId,
        Stream stream,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default);

    Task DeleteImageAsync(
        int categoryId,
        CancellationToken cancellationToken = default);
}
