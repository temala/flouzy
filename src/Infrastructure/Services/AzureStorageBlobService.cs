using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using ERP.Application.Common.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ERP.Infrastructure.Services;

public class AzureStorageBlobService : IStorageService
{
    private readonly BlobContainerClient containerClient;

    public AzureStorageBlobService(IOptions<AzureStorageSettings> azureStorageSettings)
    {
        var settings = azureStorageSettings.Value;

        if (string.IsNullOrEmpty(settings.ConnectionString))
        {
            throw new InvalidOperationException(ServicesResources.AzureStorageConnectionStringNotSetInAppSettings);
        }

        var blobServiceClient = new BlobServiceClient(settings.ConnectionString);

        if (string.IsNullOrEmpty(settings.ContainerName))
        {
            throw new InvalidOperationException(ServicesResources.ContainerNameNotSetInAppSettings);
        }

        this.containerClient = blobServiceClient.GetBlobContainerClient(settings.ContainerName);
    }

    public async Task<string> UploadAsync(string blobName, Stream data)
    {
        BlobClient blobClient = containerClient.GetBlobClient(blobName);
        await blobClient.UploadAsync(data, overwrite: true);
        return blobClient.Uri.ToString();
    }

    public async Task<FileStreamResult> DownloadAsync(string blobName)
    {
        BlobClient blobClient = containerClient.GetBlobClient(blobName);
        BlobDownloadInfo download = await blobClient.DownloadAsync();

        var contentType = download.ContentType; 
        return new FileStreamResult(download.Content, contentType)
        {
            FileDownloadName = blobName 
        };
    }
}
