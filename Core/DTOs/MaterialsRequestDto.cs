using System.ComponentModel.DataAnnotations;

namespace TestCase_Web_API.Core.DTOs;

public class MaterialsRequestDto
{
    [Required]
    public int Id { get; set; }

    [Required]
    public List<string> ItemNames { get; set; }
}
