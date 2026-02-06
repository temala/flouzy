using ERP.Application.Common.Interfaces;

namespace ERP.Infrastructure.Services;
public class ImageDownloader : IImageDownloader
{
    private readonly HttpClient client;

    public ImageDownloader(HttpClient client)
    {
        this.client = client;
    }

    public async Task<byte[]> DownloadImageAsync(string imageUrl)
    {
        return await client.GetByteArrayAsync(imageUrl);
    }
}

