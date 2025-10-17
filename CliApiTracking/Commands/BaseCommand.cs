using System.Text.Json;
using CliApiTracking.Models;
using ExpressApiTracking.Data;
using ExpressApiTracking.Models;
using ExpressApiTracking.Utils;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CliApiTracking.Commands;

using System.CommandLine;

public abstract class BaseCommand(string name, string description) : Command(name, description)
{
    protected async Task GetShipmentEventsAsync(string? countryCode = null)
    {
        using var host = Host.CreateDefaultBuilder()
            .ConfigureServices((_, services) =>
            {
                services.AddDbContext<ApplicationDbContext>(options =>
                {
                    options.UseSqlServer(Environment.GetEnvironmentVariable("DB_CONNECTION_STRING") ?? "");
                    options.UseLoggerFactory(LoggerFactory.Create(_ => {}));

                });
                services.AddScoped<ParameterService>();
            })
            .Build();

        using var scope = host.Services.CreateScope();
        var parameterService = scope.ServiceProvider.GetRequiredService<ParameterService>();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        using var httpClient = new HttpClient();

        httpClient.DefaultRequestHeaders.Add("AppKey",
            Environment.GetEnvironmentVariable("AUTH_MASTER_APP_KEY") ?? "");

        var countryIds = await parameterService.GetCountryConfig(countryCode);

        if (countryIds.Length == 0)
        {
            Console.WriteLine("No country configured to get shipment events. Please configure it in the Parameters.");
            return;
        }

        Console.WriteLine("Country ids to recover shipment events: " + string.Join(",", countryIds));

        foreach (var countryId in countryIds)
        {
            Console.WriteLine("Getting shipment events for country id: " + countryId);
            await GetShipmentsAsync(countryId, httpClient, dbContext);
        }
    }

    private async Task GetShipmentsAsync(int countryId, HttpClient httpClient, ApplicationDbContext dbContext)
    {
        var offset = 0;
        const int limit = 100;
        List<Shipment> shipments;

        var from = DateTime.UtcNow.AddDays(-90);

        do
        {
            var url = (Environment.GetEnvironmentVariable("API_REPORTS_URL") ?? "")
                      + "/shipments-report?offset=" + offset + "&limit=" + limit + "&country_id=" +
                      countryId + "&order[updated_at]=desc" + "&shipment_status_id[in]=2,3" +
                      "&updated_at[gt]=" + from.ToString("yyyy-MM-dd") + "T00:00:00";
            Console.WriteLine($"Getting shipment events from: '{url}'");
            var shipmentReportResponse = await httpClient.GetAsync(url);

            var body = await shipmentReportResponse.Content.ReadAsStringAsync();
            try
            {
                var response = JsonSerializer.Deserialize<ShipmentReportResponse>(body);
                shipments = response?.Data.Shipments ?? [];
            }
            catch (Exception e)
            {
                Console.WriteLine("Report response: " + body);
                Console.WriteLine(e.Message);
                shipments = [];
            }

            await SentToQueue(shipments, dbContext);

            offset += limit;
        } while (shipments.Count == limit);
    }

    private static async Task SentToQueue(List<Shipment> shipments, ApplicationDbContext dbContext)
    {
        if (shipments.Count == 0) return;

        const int batchSize = 100;

        var redis = Redis.GetRedisDatabase();

        for (var i = 0; i < shipments.Count; i += batchSize)
        {
            var batch = shipments.Skip(i).Take(batchSize);
            var tasks = new List<Task>();

            foreach (var shipment in batch)
            {
                var shipmentEvent = await dbContext.ShipmentEvents
                    .AsNoTracking()
                    .FirstOrDefaultAsync(se => se.ShipmentId == shipment.Id) ?? new ShipmentEvent
                {
                    ShipmentId = shipment.Id,
                    ShipmentTrackingNumber = shipment.ShipmentTrackingNumber
                };

                if (shipmentEvent.LastCheckpoint is "DS" or "CS" or "RT" or "SS" or "BR"
                    or "DD" or "DL" or "OK" or "PD" or "TP") continue;

                tasks.Add(redis.StreamAddAsync(
                    $"tracking:shipmentEvents",
                    "message",
                    JsonSerializer.Serialize(shipmentEvent)));
            }

            await Task.WhenAll(tasks);
        }
    }
}