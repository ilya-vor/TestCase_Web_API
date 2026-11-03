using GigaChatImageApi.Core.DTOs;

namespace GigaChatImageApi.Core.Interfaces;

public interface IAnalysisService
{
    Task<AnalysisResponseDto> AnalyzePhotoAsync(AnalysisRequestDto request);
    Task<MaterialsResponseDto> ConfirmMaterialsAsync(MaterialsRequestDto request);
}