namespace ExpressApiTracking.Infrastructure.Jsend;

public class JsendResponse
{
    public string? Status { get; set; }
    public object? Data { get; set; }
    public string? Message { get; set; }
}

public class JsendResponse<T>
{
    public string? Status { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
}