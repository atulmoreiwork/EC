using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using EC.Application.Interfaces.Services;

namespace EC.Infrastructure.Services;

public class AzureBlobStorageService : IBlobStorageService
{
    private readonly BlobServiceClient _blobServiceClient;

    public AzureBlobStorageService(
        BlobServiceClient blobServiceClient)
    {
        _blobServiceClient = blobServiceClient;
    }

    public async Task<string> UploadAsync(
        Stream stream,
        string fileName,
        string contentType,
        string containerName)
    {
        var containerClient =
            _blobServiceClient.GetBlobContainerClient(containerName);

        await containerClient.CreateIfNotExistsAsync();

        var blobClient =
            containerClient.GetBlobClient(fileName);

        await blobClient.UploadAsync(
            stream,
            new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders
                {
                    ContentType = contentType
                }
            });

        return blobClient.Uri.ToString();
    }

    public async Task DeleteAsync(
        string fileName,
        string containerName)
    {
        var containerClient =
            _blobServiceClient.GetBlobContainerClient(containerName);

        var blobClient =
            containerClient.GetBlobClient(fileName);

        await blobClient.DeleteIfExistsAsync();
    }
}
