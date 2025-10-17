using ExpressApiTracking.Models;

namespace ExpressApiTracking.Queues.Streams;

public class ShipmentEventStream : StreamBase
{

    public ShipmentEventStream() => Stream = "tracking:shipmentEvents";

    public List<ShipmentEvent> Read() =>
        GetList<ShipmentEvent>();

}