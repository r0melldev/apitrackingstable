namespace ExpressApiTracking.Models;

public class ShipmentEventParameters : PaginationParameters
{
    public int? ShipmentId { get; set; } = null;
    public string? ShipmentTrackingNumber { get; set; } = null;
}
