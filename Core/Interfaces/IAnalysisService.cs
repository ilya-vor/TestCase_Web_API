using TestCase_Web_API.Core.DTOs;

namespace TestCase_Web_API.Core.Interfaces;

public interface IAnalysisService
{
    Task<AnalysisResponseDto> AnalyzePhotoAsync(AnalysisRequestDto request);
    Task<MaterialsResponseDto> ConfirmMaterialsAsync(MaterialsRequestDto request);
}