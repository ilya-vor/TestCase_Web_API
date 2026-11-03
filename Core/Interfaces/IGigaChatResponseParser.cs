using GigaChatImageApi.Core.DTOs;

namespace GigaChatImageApi.Core.Interfaces;

public interface IGigaChatResponseParser
{
    List<DetectedItemDto> ParseMainItemsResponse(string response);
    List<ItemMaterialDto> ParseMaterialsResponse(string response);
}

