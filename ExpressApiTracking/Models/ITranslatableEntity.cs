namespace ExpressApiTracking.Models;

public interface ITranslatableEntity
{
    ICollection<CheckpointStatusTranslation> Translations { get; set; }

    string? GetTranslation(string languageCode, string fieldName);
    void AddTranslation(string languageCode, string fieldName, string text);
}