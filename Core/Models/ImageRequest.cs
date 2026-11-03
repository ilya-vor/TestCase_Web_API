using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GigaChatImageApi.Core.Models;

[Table("image_requests")]
public class ImageRequest
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("image_url")]
    [MaxLength(1000)]
    public string ImageUrl { get; set; }

    [Required]
    [Column("local_image_path")]
    [MaxLength(1000)]
    public string LocalImagePath { get; set; }

    [Column("giga_chat_file_id")]
    public Guid? GigaChatFileId { get; set; }

    [Required]
    [DefaultValue (1)]
    [Column("processing_stage_id")]
    public int ProcessingStageId { get; set; }  // 1 - создан, 2 - файл загружен на сервер, 3 - файл загружен в GigaChat, 4 - предметы определены, 5 - материалы определены

    [Required]
    [DefaultValue(2)]
    [Column("processing_result_id")]
    public int ProcessingResultId { get; set; } // 1 - выполняется, 2 - завершен успешно, 3 - произошла ошибка

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }


    [ForeignKey(nameof(ProcessingStageId))]
    public virtual ProcessingStage ProcessingStage { get; set; }

    [ForeignKey(nameof(ProcessingResultId))]
    public virtual ProcessingResult ProcessingResult { get; set; }


    public virtual ICollection<DetectedObject> DetectedObjects { get; set; }
    public virtual ICollection<NeuralResponse> NeuralResponses { get; set; }
}
