using ExpressApiTracking.Data;
using ExpressApiTracking.Infrastructure.Seeders;
using ExpressApiTracking.Utils;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CliApiTracking.Commands;

public class SeedCommand : BaseCommand
{
    public SeedCommand() : base("seed", "Run seeding data")
    {
        SetAction(_ => ExecuteAsync());
    }

    private static async Task<int> ExecuteAsync()
    {
        try
        {
            Console.WriteLine("Seeding start...");

            Redis.Initialize();

            var host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    services.AddDbContext<ApplicationDbContext>(options =>
                        options.UseSqlServer(Environment.GetEnvironmentVariable("DB_CONNECTION_STRING") ?? ""));
                    services.AddScoped<Seeders>();
                })
                .Build();

            var scope = host.Services.CreateScope();
            var seeders = scope.ServiceProvider.GetRequiredService<Seeders>();

            await seeders.SeedAsync();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Seeding complete");
            Console.ResetColor();

            return 0;
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error while seeding: {ex.Message}");
            Console.ResetColor();
            return 1;
        }
    }
}