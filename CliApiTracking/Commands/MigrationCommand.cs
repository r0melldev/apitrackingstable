using ExpressApiTracking.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CliApiTracking.Commands;

public class MigrationCommand : BaseCommand
{
    public MigrationCommand() : base("migrate", "Run all pending migrations")
    {
        SetAction(_ => ExecuteAsync());
    }

    private static async Task<int> ExecuteAsync()
    {
        try
        {
            Console.WriteLine("Migration start...");

            using var host = Host.CreateDefaultBuilder()
                .ConfigureServices((_, services) =>
                {
                    services.AddDbContext<ApplicationDbContext>(options =>
                    {
                        options.UseSqlServer(Environment.GetEnvironmentVariable("DB_CONNECTION_STRING") ?? "");
                        options.UseLoggerFactory(LoggerFactory.Create(_ => {}));
                    });
                })
                .Build();

            using var scope = host.Services.CreateScope();
            await using var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            Console.WriteLine("Applying migrations...");
            await dbContext.Database.MigrateAsync();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Migration complete");
            Console.ResetColor();

            return 0;
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Error.Write(ex);
            Console.ResetColor();
            return 1;
        }
    }
}