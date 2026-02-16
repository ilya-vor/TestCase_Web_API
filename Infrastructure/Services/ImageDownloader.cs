using TestCase_Web_API.Core.Interfaces;

namespace TestCase_Web_API.Infrastructure.Services;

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
