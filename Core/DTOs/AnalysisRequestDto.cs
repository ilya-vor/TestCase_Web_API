using System.ComponentModel.DataAnnotations;

namespace TestCase_Web_API.Core.DTOs;

public class AnalysisRequestDto
{
    [Required]
    [Url]
    public string PhotoUrl { get; set; }
}

