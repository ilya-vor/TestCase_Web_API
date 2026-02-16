using TestCase_Web_API.Core.DTOs;
using TestCase_Web_API.Core.Models;

namespace TestCase_Web_API.Core.Interfaces;

public interface IDatabaseService
{
    Task<ImageRequest> CreateImageRequestAsync(string url);
    Task SaveDetectedObjectsAsync(ImageRequest requestId, List<DetectedItemDto> items);
    Task SaveNeuralResponseAsync(int requestId, string type, string json);
    Task UpdateMaterialsAsync(ImageRequest request, List<ItemMaterialDto> items);
    Task<ImageRequest?> GetImageRequestAsync(int id);
    Task SaveGigaChatFileId(ImageRequest request, Guid guid);
    Task SaveLocalImagePath(ImageRequest request, string localPath);
    Task SaveChangesAsync();
}
