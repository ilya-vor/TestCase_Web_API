using System.ComponentModel.DataAnnotations;

namespace GigaChatImageApi.Core.DTOs;

public class AnalysisRequestDto
{
    [Required]
    [Url]
    public string PhotoUrl { get; set; }
}

