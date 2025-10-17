namespace ExpressApiTracking.Infrastructure.Jsend;

public static class JsendExtensions
{
    public static IServiceCollection AddJsendSupport(this IServiceCollection services)
    {
        services.AddControllers(options => { options.Filters.Add<JsendActionFilter>(); });

        return services;
    }

    public static IApplicationBuilder UseJsendExceptionHandler(this IApplicationBuilder app)
    {
        return app.UseMiddleware<JsendExceptionMiddleware>();
    }
}