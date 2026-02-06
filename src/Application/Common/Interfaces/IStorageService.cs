using Microsoft.AspNetCore.Mvc;

namespace ERP.Application.Common.Interfaces;

public interface IStorageService
{
    Task<string> UploadAsync(string blobName, Stream data);
    Task<FileStreamResult> DownloadAsync(string blobName);
}

