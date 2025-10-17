using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpressApiTracking.Models;

[Table("checkpoint_status_translation")]
public class CheckpointStatusTranslation : BaseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public long Id { get; init; }

    [Required]
    [Column("checkpoint_status_id")]
    public long CheckpointStatusId { get; set; }

    [Required]
    [Column("field_name")]
    [StringLength(255)]
    public string FieldName { get; set; } = string.Empty;

    [Required]
    [StringLength(5)]
    [Column("language_code")]
    public string LanguageCode { get; set; } = string.Empty;

    [Required]
    [Column("localization")]
    public string Localization { get; set; } = string.Empty;
}