using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestCase_Web_API.Core.Models;

[Table("object_materials")]
public class ObjectMaterial
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("detected_object_id")]
    public int DetectedObjectId { get; set; }

    [Required]
    [Column("material_id")]
    public int MaterialId { get; set; }

    [Column("confidence")]
    public double? Confidence { get; set; }


    [ForeignKey("DetectedObjectId")]
    public virtual DetectedObject DetectedObject { get; set; }

    [ForeignKey("MaterialId")]
    public virtual Material Material { get; set; }
}
