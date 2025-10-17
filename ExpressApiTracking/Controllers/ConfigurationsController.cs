using ExpressApiTracking.Infrastructure.Jsend;
using ExpressApiTracking.Models;
using ExpressApiTracking.Requests;
using ExpressApiTracking.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpressApiTracking.Controllers;

[Authorize]
[ApiController]
[Route("api/configurations")]
public class ConfigurationsController(IConfigurationService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<Configuration>>> GetAll([FromQuery] PaginationParameters parameters)
    {
        var result = await service.GetAllAsync(parameters);

        return Ok(result);
    }

    [HttpGet("{id:long}")]
    public async Task<OkObjectResult> GetById(long id)
    {
        var configuration = await service.GetByIdAsync(id);
        if (configuration == null)
            throw new Exception("Configuration not found");

        return Ok(new { configuration });
    }

    [HttpPost]
    public async Task<OkObjectResult> Create(ConfigurationCreateRequest configurationRequest)
    {
        var configuration = await service.CreateAsync(configurationRequest);
        return Ok(new { configuration });
    }

    [HttpPut("{id:long}")]
    public async Task<OkObjectResult> Update(long id, ConfigurationRequest configurationRequest)
    {
        var configuration = await service.UpdateAsync(id, configurationRequest);
        if (configuration == null)
            throw new Exception("Configuration not found");
        return Ok(new { configuration });
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var result = await service.DeleteAsync(id);
        if (!result)
            throw new Exception("Configuration not found");
        return Ok();
    }
}