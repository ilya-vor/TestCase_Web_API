using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GigaChatImageApi.Core.Models;

[Table("neural_responses")]
public class NeuralResponse
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("image_request_id")]
    public int ImageRequestId { get; set; }

    [Required]
    [Column("response_type")]
    [MaxLength(50)]
    public string ResponseType { get; set; } // "objects" или "materials"

    [Required]
    [Column("raw_json")]
    public string RawJson { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }


    [ForeignKey("ImageRequestId")]
    public virtual ImageRequest ImageRequest { get; set; }
}
