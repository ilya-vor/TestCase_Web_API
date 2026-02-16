using Microsoft.EntityFrameworkCore;
using TestCase_Web_API.Core.DTOs;
using TestCase_Web_API.Core.Models;
using TestCase_Web_API.Core.Interfaces;
using TestCase_Web_API.Infrastructure.Data;

namespace TestCase_Web_API.Infrastructure.Services;

public class DatabaseService : IDatabaseService
{
    private readonly ApplicationDbContext _context;

    public DatabaseService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ImageRequest> CreateImageRequestAsync(string url)
    {
        var request = new ImageRequest
        {
            ImageUrl = url,
            CreatedAt = DateTime.UtcNow
        };

        _context.ImageRequests.Add(request);
        await _context.SaveChangesAsync();

        return request;
    }

    public async Task SaveDetectedObjectsAsync(ImageRequest request, List<DetectedItemDto> items)
    {
        var objects = items.Select(item => new DetectedObject
        {
            ImageRequestId = request.Id,
            Name = item.Name,
            Confidence = item.Confidence
        });

        _context.DetectedObjects.AddRange(objects);

        await _context.SaveChangesAsync();
    }

    public async Task SaveNeuralResponseAsync(int requestId, string type, string json)
    {
        _context.NeuralResponses.Add(new NeuralResponse
        {
            ImageRequestId = requestId,
            ResponseType = type,
            RawJson = json,
            CreatedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
    }

    public async Task UpdateMaterialsAsync(ImageRequest request, List<ItemMaterialDto> items)
    {
        foreach (var item in items)
        {
            var detected = request.DetectedObjects
                .FirstOrDefault(d => d.Name.Equals(item.ItemName, StringComparison.OrdinalIgnoreCase))
                ?? new DetectedObject { ImageRequestId = request.Id, Name = item.ItemName };

            if (detected.Id == 0)
                _context.DetectedObjects.Add(detected);

            var oldMaterials = _context.ObjectMaterials
                .Where(x => x.DetectedObjectId == detected.Id);
            _context.ObjectMaterials.RemoveRange(oldMaterials);

            foreach (var materialInfo in item.Materials)
            {
                var material = await _context.Materials
                    .FirstOrDefaultAsync(m => m.Name == materialInfo.Name)
                    ?? new Material { Name = materialInfo.Name };

                if (material.Id == 0)
                    _context.Materials.Add(material);

                _context.ObjectMaterials.Add(new ObjectMaterial
                {
                    DetectedObject = detected,
                    Material = material,
                    Confidence = materialInfo.Confidence
                });
            }
        }
        await _context.SaveChangesAsync();
    }

    public async Task<ImageRequest?> GetImageRequestAsync(int id)
    {
        return await _context.ImageRequests
            .Include(r => r.DetectedObjects)
            .ThenInclude(d => d.ObjectMaterials)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task SaveGigaChatFileId(ImageRequest request, Guid guid)
    {
        request.GigaChatFileId = guid;
        await _context.SaveChangesAsync();
    }

    public async Task SaveLocalImagePath(ImageRequest request, string localPath)
    {
        request.LocalImagePath = localPath;
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
