using System.Text.Json;
using GigaChatImageApi.Core.DTOs;
using GigaChatImageApi.Core.Interfaces;

namespace GigaChatImageApi.Infrastructure.Services;

public class GigaChatResponseParser : IGigaChatResponseParser
{
    public List<DetectedItemDto> ParseMainItemsResponse(string response)
    {
        try
        {
            var root = ExtractJson(response);
            if (root == null || !root.Value.TryGetProperty("items", out var items))
                return new List<DetectedItemDto>();

            return items.EnumerateArray()
                .Select(x => new DetectedItemDto
                {
                    Name = x.GetProperty("name").GetString() ?? string.Empty,
                    Confidence = x.TryGetProperty("confidence", out var c) ? c.GetDouble() : null
                }).ToList();
        }
        catch
        {
            return new List<DetectedItemDto>();
        }
    }

    public List<ItemMaterialDto> ParseMaterialsResponse(string response)
    {
        try
        {
            var root = ExtractJson(response);
            if (root == null || !root.Value.TryGetProperty("items", out var items))
                return new List<ItemMaterialDto>();

            return items.EnumerateArray()
                .Select(item => new ItemMaterialDto
                {
                    ItemName = item.GetProperty("name").GetString() ?? string.Empty,
                    Materials = item.TryGetProperty("materials", out var mats)
                        ? mats.EnumerateArray()
                              .Select(m => new MaterialInfoDto
                              {
                                  Name = m.GetProperty("name").GetString() ?? string.Empty,
                                  Confidence = m.TryGetProperty("confidence", out var c) ? c.GetDouble() : null
                              }).ToList()
                        : new List<MaterialInfoDto>()
                }).ToList();
        }
        catch
        {
            return new List<ItemMaterialDto>();
        }
    }

    private static JsonElement? ExtractJson(string response)
    {
        var start = response.IndexOf('{');
        var end = response.LastIndexOf('}') + 1;
        if (start < 0 || end <= start)
            return null;

        using var doc = JsonDocument.Parse(response[start..end]);
        return doc.RootElement.Clone();
    }
}
