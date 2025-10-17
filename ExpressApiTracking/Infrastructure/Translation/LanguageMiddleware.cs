namespace ExpressApiTracking.Infrastructure.Translation;

public class LanguageMiddleware(RequestDelegate next)
{
    public async Task Invoke(HttpContext context)
    {
        var language = context.Request.GetTypedHeaders()
            .AcceptLanguage
            ?.OrderByDescending(x => x.Quality ?? 1)
            .FirstOrDefault()?.Value.ToString();
        
        // Default language if none specified
        language = string.IsNullOrEmpty(language) ? "en" : language;
        
        context.Items["CurrentLanguage"] = language;
        
        await next(context);
    }
}