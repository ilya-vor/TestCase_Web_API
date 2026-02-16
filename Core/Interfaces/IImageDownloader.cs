namespace TestCase_Web_API.Core.Interfaces;

public interface IImageDownloader
{
    Task<byte[]> DownloadAsync(string url);
}
