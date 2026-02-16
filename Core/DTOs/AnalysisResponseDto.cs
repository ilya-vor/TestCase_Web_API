namespace TestCase_Web_API.Core.DTOs;

public class AnalysisResponseDto
{
    public int Id { get; set; }
    public List<DetectedItemDto> MainItems { get; set; }
}
