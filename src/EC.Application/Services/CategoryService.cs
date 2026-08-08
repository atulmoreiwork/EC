using AutoMapper;
using EC.Application.Common.Exceptions;
using EC.Application.Features.Categories.DTOs;
using EC.Application.Interfaces;
using EC.Application.Interfaces.Repositories;
using EC.Application.Interfaces.Services;
using EC.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EC.Application.Services;

public class CategoryService : ICategoryService
{
    private const string ContainerName = "categories";

    private readonly ICategoryRepository _categoryRepository;
    private readonly IBlobStorageService _blobStorageService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(
        ICategoryRepository categoryRepository,
        IBlobStorageService blobStorageService,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<CategoryService> logger)
    {
        _categoryRepository = categoryRepository;
        _blobStorageService = blobStorageService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IReadOnlyList<CategoryResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var categories =
            await _categoryRepository.GetAllAsync(
                cancellationToken);

        return _mapper.Map<IReadOnlyList<CategoryResponseDto>>(
            categories);
    }

    public async Task<CategoryResponseDto?> GetByIdAsync(
        int categoryId,
        CancellationToken cancellationToken = default)
    {
        var category =
            await _categoryRepository.GetByIdAsync(
                categoryId,
                cancellationToken);

        if (category == null)
            return null;

        return _mapper.Map<CategoryResponseDto>(category);
    }

    public async Task<int> CreateAsync(
        CreateCategoryRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var exists =
            await _categoryRepository.ExistsByNameAsync(
                request.Name,
                cancellationToken);

        if (exists)
            throw new BadRequestException(
                "Category already exists.");

        var category =
            _mapper.Map<Category>(request);

        category.IsActive = true;

        await _categoryRepository.AddAsync(
            category,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        _logger.LogInformation(
            "Category {CategoryId} created.",
            category.CategoryId);

        return category.CategoryId;
    }

    public async Task UpdateAsync(
        int categoryId,
        UpdateCategoryRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var category =
            await _categoryRepository.GetByIdAsync(
                categoryId,
                cancellationToken);

        if (category == null)
            throw new NotFoundException(
                "Category not found.");

        var duplicate =
            await _categoryRepository.ExistsByNameAsync(
                request.Name,
                cancellationToken);

        if (duplicate &&
            !string.Equals(
                category.Name,
                request.Name,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new BadRequestException(
                "Category name already exists.");
        }

        category.Name = request.Name;
        category.Description = request.Description;
        category.IsActive = request.IsActive;

        _categoryRepository.Update(category);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        _logger.LogInformation(
            "Category {CategoryId} updated.",
            categoryId);
    }

    public async Task DeleteAsync(
        int categoryId,
        CancellationToken cancellationToken = default)
    {
        var category =
            await _categoryRepository.GetByIdAsync(
                categoryId,
                cancellationToken);

        if (category == null)
            throw new NotFoundException(
                "Category not found.");

        category.IsActive = false;

        _categoryRepository.Update(category);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        _logger.LogInformation(
            "Category {CategoryId} soft deleted.",
            categoryId);
    }

    public async Task<string> UploadImageAsync(
        int categoryId,
        Stream stream,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        var category =
            await _categoryRepository.GetByIdAsync(
                categoryId,
                cancellationToken);

        if (category == null)
            throw new NotFoundException(
                "Category not found.");

        ValidateImage(fileName, contentType);

        var extension =
            Path.GetExtension(fileName);

        var blobFileName =
            $"{categoryId}/{Guid.NewGuid():N}{extension}";

        var imageUrl =
            await _blobStorageService.UploadAsync(
                stream,
                blobFileName,
                contentType,
                ContainerName);

        category.ImageUrl = imageUrl;

        _categoryRepository.Update(category);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        _logger.LogInformation(
            "Image uploaded for category {CategoryId}.",
            categoryId);

        return imageUrl;
    }

    public async Task DeleteImageAsync(
        int categoryId,
        CancellationToken cancellationToken = default)
    {
        var category =
            await _categoryRepository.GetByIdAsync(
                categoryId,
                cancellationToken);

        if (category == null)
            throw new NotFoundException(
                "Category not found.");

        if (string.IsNullOrWhiteSpace(category.ImageUrl))
            return;

        var blobFileName =
            ExtractBlobFileName(category.ImageUrl);

        await _blobStorageService.DeleteAsync(
            blobFileName,
            ContainerName);

        category.ImageUrl = null;

        _categoryRepository.Update(category);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        _logger.LogInformation(
            "Image deleted for category {CategoryId}.",
            categoryId);
    }

    private static void ValidateImage(
        string fileName,
        string contentType)
    {
        var allowedTypes = new[]
        {
            "image/jpeg",
            "image/png",
            "image/webp"
        };

        if (!allowedTypes.Contains(
                contentType,
                StringComparer.OrdinalIgnoreCase))
        {
            throw new BadRequestException(
                "Only JPG, PNG and WebP images are allowed.");
        }

        var extension =
            Path.GetExtension(fileName)
                .ToLowerInvariant();

        var allowedExtensions = new[]
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };

        if (!allowedExtensions.Contains(extension))
        {
            throw new BadRequestException(
                "Invalid image extension.");
        }
    }

    private static string ExtractBlobFileName(
        string imageUrl)
    {
        var uri = new Uri(imageUrl);

        var segments =
            uri.AbsolutePath
                .Split('/', StringSplitOptions.RemoveEmptyEntries);

        // First segment is container name.
        return string.Join(
            "/",
            segments.Skip(1));
    }
}
