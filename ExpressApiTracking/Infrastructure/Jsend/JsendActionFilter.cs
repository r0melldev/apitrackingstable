using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ExpressApiTracking.Infrastructure.Jsend;

public class JsendActionFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var executedContext = await next();

        if (executedContext.Exception != null)
        {
            // Las excepciones son manejadas por el middleware de excepciones
            return;
        }

        if (executedContext.Result is ObjectResult objectResult)
        {
            var jsendResponse = new JsendResponse
            {
                Status = "success",
                Data = objectResult.Value,
                Message = null
            };

            executedContext.Result = new ObjectResult(jsendResponse)
            {
                StatusCode = objectResult.StatusCode
            };
        }
    }
}