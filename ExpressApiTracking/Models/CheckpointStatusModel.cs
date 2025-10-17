using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ExpressApiTracking.Models;

[Table("checkpoint_status")]
public class CheckpointStatus : BaseEntity, ITranslatableEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public long Id { get; init; }

    [Required]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Column("checkpoints")]
    public string[] Checkpoints { get; set; } = [];

    public virtual ICollection<CheckpointStatusTranslation> Translations { get; set; } = new List<CheckpointStatusTranslation>();

    public string? GetTranslation(string languageCode, string fieldName)
    {
        return Translations?
            .FirstOrDefault(t => t.LanguageCode == languageCode && t.FieldName == fieldName)?
            .Localization;
    }

    public void AddTranslation(string languageCode, string fieldName, string text)
    {
        var existing = Translations.FirstOrDefault(t => 
            t.LanguageCode == languageCode && t.FieldName == fieldName);
        
        if (existing != null)
        {
            existing.Localization = text;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            Translations.Add(new CheckpointStatusTranslation
            {
                CheckpointStatusId = Id,
                LanguageCode = languageCode,
                FieldName = fieldName,
                Localization = text,
                CreatedAt = DateTime.UtcNow
            });
        }
    }
    
    public CheckpointStatus LoadTranslations(string languageCode)
    {
        Name = GetTranslation(languageCode, "Name") ?? Name;
        return this;
    }
}