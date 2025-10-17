using System.Security.Authentication;

namespace ExpressApiTracking.Infrastructure.Jsend;

public class JsendExceptionMiddleware(
    RequestDelegate next,
    ILogger<JsendExceptionMiddleware> logger,
    IHostEnvironment env)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        logger.LogError(exception, "Not managed error");

        var response = context.Response;
        response.ContentType = "application/json";

        var jsendResponse = new JsendResponse();

        switch (exception)
        {
            case JsendException jsendEx:
                response.StatusCode = jsendEx.StatusCode;
                jsendResponse.Status = "fail";
                jsendResponse.Message = jsendEx.Message;
                break;

            case AuthenticationException:
                response.StatusCode = StatusCodes.Status401Unauthorized;
                jsendResponse.Status = "fail";
                jsendResponse.Message = "Unauthenticated.";
                break;

            case UnauthorizedAccessException:
                response.StatusCode = StatusCodes.Status403Forbidden;
                jsendResponse.Status = "fail";
                jsendResponse.Message = "Forbidden.";
                break;

            default:
                response.StatusCode = StatusCodes.Status500InternalServerError;
                jsendResponse.Status = "error";
                jsendResponse.Message = env.IsDevelopment()
                    ? exception.ToString()
                    : "Ha ocurrido un error interno del servidor";
                break;
        }

        await response.WriteAsJsonAsync(jsendResponse);
    }
}