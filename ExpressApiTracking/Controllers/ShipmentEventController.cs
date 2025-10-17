using ExpressApiTracking.Infrastructure.Jsend;
using ExpressApiTracking.Models;
using ExpressApiTracking.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpressApiTracking.Controllers;

[Authorize]
[ApiController]
[Route("api/shipment-events/")]
public class ShipmentEventController(IShipmentEventService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<CheckpointStatus>>> GetAll([FromQuery] ShipmentEventParameters parameters)
    {
        var result = await service.GetAllAsync(parameters);

        return Ok(result);
    }
}
