using ExpressApiTracking.Infrastructure.Seeders;
using Serilog;

namespace ExpressApiTracking.Extensions;

public static class SeedDataExtensions
{
    /// <summary>
    /// Adds data seeding services to the application's dependency injection container.
    /// </summary>
    /// <param name="services">The application's <see cref="IServiceCollection"/> for adding services to the container.</param>
    /// <returns>The updated <see cref="IServiceCollection"/> with the data seeding services registered.</returns>
    public static IServiceCollection AddDataSeeding(this IServiceCollection services)
    {
        services.AddScoped<Seeders>();
        return services;
    }

    public static async Task<IApplicationBuilder> UseDataSeeding(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        try
        {
            var seeder = scope.ServiceProvider.GetRequiredService<Seeders>();
            await seeder.SeedAsync();
            
            Log.Information("Seeding Complete");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error while seeding data");
            throw;
        }

        return app;
    }
}