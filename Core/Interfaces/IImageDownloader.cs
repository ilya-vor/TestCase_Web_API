namespace GigaChatImageApi.Core.Interfaces;

public interface IImageDownloader
{
    Task<byte[]> DownloadAsync(string url);
}
