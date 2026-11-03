namespace GigaChatImageApi.Core.DTOs;

public class AnalysisResponseDto
{
    public int Id { get; set; }
    public List<DetectedItemDto> MainItems { get; set; }
}
