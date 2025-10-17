using ExpressApiTracking.Infrastructure.Jsend;
using ExpressApiTracking.Models;
using ExpressApiTracking.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpressApiTracking.Controllers;

[Authorize]
[ApiController]
[Route("api/checkpoint-status/")]
public class CheckpointStatusController(ICheckpointStatusService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<CheckpointStatus>>> GetAll([FromQuery] PaginationParameters parameters)
    {
        var result = await service.GetAllAsync(parameters);

        return Ok(result);
    }

    [HttpGet("{id:long}")]
    public async Task<Dictionary<string, object>> GetById(long id)
    {
        var checkpointStatus = await service.GetByIdAsync(id);
        if (checkpointStatus == null)
            throw new Exception("checkpoint Status not found");

        return new Dictionary<string, object>
        {
            { "checkpointStatus", checkpointStatus }
        };
    }

    [HttpPost]
    public async Task<Dictionary<string, object>> Create(CheckpointStatus checkpointStatus)
    {
        var created = await service.CreateAsync(checkpointStatus);
        return new Dictionary<string, object>
        {
            { "checkpointStatus", created }
        };
    }

    [HttpPut("{id:long}")]
    public async Task<Dictionary<string, object>> Update(long id, CheckpointStatus checkpointStatus)
    {
        var updated = await service.UpdateAsync(id, checkpointStatus);
        if (updated == null) 
            throw new Exception("checkpoint Status not found");
        return new Dictionary<string, object>
        {
            { "checkpointStatus", updated }
        };
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var result = await service.DeleteAsync(id);
        if (!result)
            throw new Exception("checkpoint Status not found");
        return Ok();
    }
}
