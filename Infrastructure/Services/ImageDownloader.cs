using GigaChatImageApi.Core.Interfaces;

namespace GigaChatImageApi.Infrastructure.Services;

public class ImageDownloader : IImageDownloader
{
    private readonly HttpClient _httpClient;

    public ImageDownloader(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<byte[]> DownloadAsync(string url)
    {
        using var response = await _httpClient.GetAsync(url);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsByteArrayAsync();
    }
}
