namespace ExpressApiTracking.Services;

public class TranslationService(IHttpContextAccessor httpContextAccessor) : ITranslationService
{
    public string GetCurrentLanguage()
    {
        return httpContextAccessor.HttpContext?.Items["CurrentLanguage"] as string ?? "en";
    }
}