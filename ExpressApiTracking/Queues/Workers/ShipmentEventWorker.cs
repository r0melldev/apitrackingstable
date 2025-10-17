using System.Text.Json;
using ExpressApiTracking.Data;
using ExpressApiTracking.Models;
using ExpressApiTracking.Queues.Streams;
using ExpressApiTracking.Utils;
using Microsoft.EntityFrameworkCore;
using Serilog;
using StackExchange.Redis;

namespace ExpressApiTracking.Queues.Workers;

public class ShipmentEventWorker(IServiceProvider serviceProvider) : BackgroundService
{
    private readonly IDatabase _redis = Redis.GetRedisDatabase();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var shipmentEventStream = new ShipmentEventStream();
        using var scope = serviceProvider.CreateScope();
        await using var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        ILastShipmentCheckpointService lastShipmentCheckpointService;
        try
        {
            lastShipmentCheckpointService =
                scope.ServiceProvider.GetRequiredService<ILastShipmentCheckpointService>();
            await lastShipmentCheckpointService.Initialize(dbContext);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error while initializing last shipment checkpoint service. Shutting down worker...");
            return;
        }

        var parallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = 20,
            CancellationToken = stoppingToken
        };

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var registers = shipmentEventStream.Read();

                if (registers.Count != 0)
                {
                    List<ShipmentEvent> shipmentEvents = [];
                    await Parallel.ForEachAsync(registers, parallelOptions, async (register, _) =>
                    {
                        try
                        {
                            var response =
                                await lastShipmentCheckpointService.GetLastShipmentStatus(register
                                    .ShipmentTrackingNumber);

                            if (string.IsNullOrEmpty(response.Checkpoint)) return;
                            register.LastCheckpoint = response.Checkpoint;
                            register.ServiceResponse = response.Response ?? response.Message;
                            lock (shipmentEvents)
                            {
                                shipmentEvents.Add(register);
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error(ex, "Error processing shipment event");
                        }
                    });

                    await SaveShipmentEvents(dbContext, shipmentEvents.ToList());
                }

                await Task.Delay(500, stoppingToken);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                Console.WriteLine("Fail processing");
                await Task.Delay(1000, stoppingToken);
            }
        }
    }

    private async Task SaveShipmentEvents(ApplicationDbContext dbContext, List<ShipmentEvent> shipmentEvents)
    {
        try
        {
            var newEvents = shipmentEvents.Where(x => x.Id == 0).ToList();
            var updateEvents = shipmentEvents.Where(x => x.Id != 0).ToList();

            if (updateEvents.Count != 0)
            {
                var ids = updateEvents.Select(x => x.Id).ToList();
                var existingEvents = await dbContext.ShipmentEvents
                    .Where(x => ids.Contains(x.Id))
                    .ToListAsync();

                foreach (var existing in existingEvents)
                {
                    var updated = updateEvents.First(x => x.Id == existing.Id);
                    existing.LastCheckpoint = updated.LastCheckpoint;
                    existing.ServiceResponse = updated.ServiceResponse;
                    existing.UpdatedAt = DateTime.UtcNow;
                }
            }

            if (newEvents.Count != 0)
            {
                await dbContext.ShipmentEvents.AddRangeAsync(newEvents);
            }

            await dbContext.SaveChangesAsync();
            await PublishToRedis(updateEvents.Concat(newEvents));
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error saving shipment events");
            throw;
        }
    }

    private async Task PublishToRedis(IEnumerable<ShipmentEvent> events)
    {
        const int batchSize = 100;
        var batches = events.Chunk(batchSize);

        foreach (var batch in batches)
        {
            var tasks = batch.Select(item =>
                _redis.StreamAddAsync(
                    "streamCompute.tracking.ShipmentEvent",
                    "message",
                    JsonSerializer.Serialize(item)));

            await Task.WhenAll(tasks);
        }
    }
}