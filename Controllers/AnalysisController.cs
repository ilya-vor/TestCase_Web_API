using Microsoft.AspNetCore.Mvc;
using TestCase_Web_API.Core.DTOs;
using TestCase_Web_API.Core.Interfaces;

namespace TestCase_Web_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnalysisController : ControllerBase
{
    private readonly IAnalysisService _analysisService;

    public AnalysisController(IAnalysisService analysisService)
    {
        _analysisService = analysisService;
    }

    [HttpPost("analyze")]
    public async Task<ActionResult<AnalysisResponseDto>> AnalyzePhoto([FromBody] AnalysisRequestDto request)
    {
        try
        {
            var result = await _analysisService.AnalyzePhotoAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Ошибка при анализе фотографии: {ex.Message}");
        }
    }

    [HttpPost("confirm-materials")]
    public async Task<ActionResult<MaterialsResponseDto>> ConfirmAndAnalyzeMaterials([FromBody] MaterialsRequestDto request)
    {
        try
        {
            var result = await _analysisService.ConfirmMaterialsAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Ошибка при определении материалов: {ex.Message}");
        }
    }
}
