using System.Security.Cryptography;
using System.Text;
using TestCase_Web_API.Core.Interfaces;

namespace TestCase_Web_API.Infrastructure.Services;

public class FileStorageService : IFileStorageService
{
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<FileStorageService> _logger;
    private readonly string _imagesDirectory;

    public FileStorageService(IWebHostEnvironment environment, ILogger<FileStorageService> logger)
    {
        _environment = environment;
        _logger = logger;
        _imagesDirectory = Path.Combine(_environment.ContentRootPath, "UploadedImages");

        if (!Directory.Exists(_imagesDirectory))
        {
            Directory.CreateDirectory(_imagesDirectory);
        }
    }

    public async Task<string> SaveImageAsync(byte[] imageBytes, string url)
    {
        try
        {
            using var sha256 = SHA256.Create();
            var urlHash = sha256.ComputeHash(Encoding.UTF8.GetBytes(url));
            var hashString = Convert.ToHexString(urlHash).Substring(0, 16);
            var fileName = $"{hashString}_{DateTime.UtcNow:yyyyMMddHHmmssfff}.jpg";
            var filePath = Path.Combine(_imagesDirectory, fileName);

            await File.WriteAllBytesAsync(filePath, imageBytes);
            _logger.LogInformation($"Изображение сохранено: {filePath}");

            return filePath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при сохранении изображения");
            throw;
        }
    }

    public string GetImagesDirectory() => _imagesDirectory;
}
