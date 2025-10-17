using ExpressApiTracking.Data;

namespace ExpressApiTracking.Utils;

public interface ILastShipmentCheckpointService: IDisposable
{
    Task Initialize(ApplicationDbContext? dbContext = null);
    Task<LastCheckpointResponse> GetLastShipmentStatus(string shipmentTrackingNumber);
}

public class LastCheckpointResponse
{
    public string? Checkpoint { get; set; } = string.Empty;
    public string? Response { get; set; }
    public string? Message { get; set; }
}