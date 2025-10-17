using System.CommandLine;
using System.Text.Json;
using ExpressApiTracking.Data;
using ExpressApiTracking.Utils;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CliApiTracking.Commands;

public class RedisRefreshCommand : BaseCommand
{
    public RedisRefreshCommand() : base("redis:refresh", "Redis refresh command")
    {
        var fromOption = new Option<DateTime?>("--from")
        {
            Description = "Init date (format: yyyy-MM-dd HH:mm:ss.fff)"
        };

        var toOption = new Option<DateTime?>("--to")
        {
            Description = "Final date (format: yyyy-MM-dd HH:mm:ss.fff)"
        };

        Options.Add(fromOption);
        Options.Add(toOption);

        SetAction(parseResult => ExecuteAsync(parseResult.GetValue(fromOption), parseResult.GetValue(toOption)));
    }

    private static async Task<int> ExecuteAsync(DateTime? from, DateTime? to)
    {
        Console.WriteLine("Redis refresh command start");
        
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

        Redis.Initialize();
        var redis = Redis.GetRedisDatabase();

        var checkpointStatusList = await dbContext.CheckpointStatuses.AsNoTracking().ToListAsync();
        var tasks = (from checkpointStatus in checkpointStatusList
                select redis.StreamAddAsync("streamCompute.tracking.CheckpointStatus", "message",
                    JsonSerializer.Serialize(checkpointStatus)))
            .Cast<Task>().ToList();
        await Task.WhenAll(tasks);
        Console.WriteLine($"CheckpointStatuses sent to stream compute ({checkpointStatusList.Count})");

        var shipmentEventsList = await dbContext.ShipmentEvents.AsNoTracking()
            .Where(shipmentEvent => shipmentEvent.UpdatedAt > from && shipmentEvent.UpdatedAt < to)
            .ToListAsync();
        tasks = (from shipmentEvent in shipmentEventsList
                select redis.StreamAddAsync("streamCompute.tracking.ShipmentEvent", "message",
                    JsonSerializer.Serialize(shipmentEvent)))
            .Cast<Task>().ToList();
        await Task.WhenAll(tasks);
        Console.WriteLine($"ShipmentEvents sent to stream compute from {from} to {to} ({shipmentEventsList.Count})");

        Console.WriteLine("Redis refresh command complete");
        return 0;
    }
}