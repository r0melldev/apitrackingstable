namespace ExpressApiTracking.Infrastructure.Jsend;

public class JsendException(string message, int statusCode = 400) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
