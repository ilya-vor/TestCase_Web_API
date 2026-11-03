namespace GigaChatImageApi.Core.Interfaces;

public interface IFileStorageService
{
    Task<string> SaveImageAsync(byte[] imageBytes, string url);
    string GetImagesDirectory();
}
