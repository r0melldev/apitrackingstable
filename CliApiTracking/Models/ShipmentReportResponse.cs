using System.Text.Json.Serialization;

namespace CliApiTracking.Models;

public class ShipmentReportResponse
{
    [JsonPropertyName("data")]
    public ShipmentReportData Data { get; set; } = new();
}

public class ShipmentReportData
{
    [JsonPropertyName("shipments")]
    public List<Shipment> Shipments { get; set; } = new();
}

public class Shipment
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("shipment_tracking_number")]
    public string ShipmentTrackingNumber { get; set; } = string.Empty;
}
