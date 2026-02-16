using TestCase_Web_API.Core.DTOs;

namespace TestCase_Web_API.Core.Interfaces;

public interface IGigaChatResponseParser
{
    List<DetectedItemDto> ParseMainItemsResponse(string response);
    List<ItemMaterialDto> ParseMaterialsResponse(string response);
}

