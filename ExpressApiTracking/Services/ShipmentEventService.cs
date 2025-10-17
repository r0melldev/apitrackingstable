using ExpressApiTracking.Data;
using ExpressApiTracking.Infrastructure.Jsend;
using ExpressApiTracking.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpressApiTracking.Services;

public class ShipmentEventService(ApplicationDbContext context) : IShipmentEventService
{
    public async Task<PagedResult<ShipmentEvent>> GetAllAsync(ShipmentEventParameters parameters)
    {
        var query = context.ShipmentEvents.AsNoTracking();
        if (parameters.ShipmentId.HasValue)
            query = query.Where(se => se.ShipmentId == parameters.ShipmentId);

        if (!string.IsNullOrEmpty(parameters.ShipmentTrackingNumber))
            query = query.Where(se => se.ShipmentTrackingNumber == parameters.ShipmentTrackingNumber);

        var total = await query.CountAsync();
        var shipmentEvents = await query
            .Skip(parameters.Offset)
            .Take(parameters.Limit)
            .ToListAsync();

        return new PagedResult<ShipmentEvent>(shipmentEvents, total);
    }
}