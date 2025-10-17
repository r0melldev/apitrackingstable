using System.Text.RegularExpressions;
using ExpressApiTracking.Data;
using ExpressApiTracking.Infrastructure.Jsend;
using ExpressApiTracking.Models;
using ExpressApiTracking.Requests;
using Microsoft.EntityFrameworkCore;

namespace ExpressApiTracking.Services;

public class ConfigurationService(ApplicationDbContext context) : IConfigurationService
{
    public async Task<PagedResult<Configuration>> GetAllAsync(PaginationParameters parameters)
    {
        var query = context.Configurations.AsNoTracking();
        var total = await query.CountAsync();
        var configurations = await query
            .Skip(parameters.Offset)
            .Take(parameters.Limit)
            .ToListAsync();

        return new PagedResult<Configuration>(configurations, total);
    }

    public async Task<Configuration?> GetByIdAsync(long id)
    {
        return await context.Configurations.FindAsync(id);
    }

    public async Task<Configuration> CreateAsync(ConfigurationCreateRequest configurationRequest)
    {
        var configuration = new Configuration
        {
            Parameter = configurationRequest.Parameter,
            Value = configurationRequest.Value,
            Regex = configurationRequest.Regex,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        context.Configurations.Add(configuration);
        await context.SaveChangesAsync();
        return configuration;
    }

    public async Task<Configuration?> UpdateAsync(long id, ConfigurationRequest configurationRequest)
    {
        var existing = await context.Configurations.FindAsync(id);
        if (existing == null) return null;
        
        if (!Regex.IsMatch(configurationRequest.Value, existing.Regex ?? string.Empty))
            throw new JsendException("Invalid value");

        context.Entry(existing).CurrentValues.SetValues(new
        {
            configurationRequest.Value,
            UpdatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(long id)
    {
        var configuration = await context.Configurations.FindAsync(id);
        if (configuration == null) return false;

        context.Configurations.Remove(configuration);
        await context.SaveChangesAsync();
        return true;
    }
}