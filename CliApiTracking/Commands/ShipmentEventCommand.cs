using System.CommandLine;
using ExpressApiTracking.Utils;

namespace CliApiTracking.Commands;

public class ShipmentEventCommand : BaseCommand
{
    public ShipmentEventCommand() : base("shipment-event", "Shipment Event command")
    {
        var countryCode = new Option<string?>("--countryCode")
        {
            Description = "Country code"
        };

        Options.Add(countryCode);
        SetAction(parseResult => ExecuteAsync(parseResult.GetValue(countryCode)));
    }

    private async Task<int> ExecuteAsync(string? countryCode)
    {
        Console.WriteLine("Shipment Event command start");
        Redis.Initialize();
        await GetShipmentEventsAsync(countryCode);
        Console.WriteLine("Shipment Event command complete");
        return 0;
    }

}