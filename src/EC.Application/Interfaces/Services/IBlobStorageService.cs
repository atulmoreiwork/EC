
using EC.Application.Features.Authentication.DTOs;

namespace EC.Application.Interfaces.Services;

public interface IBlobStorageService
{
    Task<string> UploadAsync(
        Stream stream,
        string fileName,
        string contentType,
        string containerName);

    Task DeleteAsync(
        string fileName,
        string containerName);
}
