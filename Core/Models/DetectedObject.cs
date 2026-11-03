using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GigaChatImageApi.Core.Models;

[Table("detected_objects")]
public class DetectedObject
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("image_request_id")]
    public int ImageRequestId { get; set; }

    [Required]
    [Column("name")]
    [MaxLength(255)]
    public string Name { get; set; }

    [Column("confidence")]
    public double? Confidence { get; set; }


    [ForeignKey("ImageRequestId")]
    public virtual ImageRequest ImageRequest { get; set; }

    public virtual ICollection<ObjectMaterial> ObjectMaterials { get; set; }
}
