using ExpressApiTracking.Infrastructure.Jsend;
using ExpressApiTracking.Models;
using ExpressApiTracking.Requests;

namespace ExpressApiTracking.Services;

public interface IConfigurationService
{
    Task<PagedResult<Configuration>> GetAllAsync(PaginationParameters parameters);
    Task<Configuration?> GetByIdAsync(long id);
    Task<Configuration> CreateAsync(ConfigurationCreateRequest configurationRequest);
    Task<Configuration?> UpdateAsync(long id, ConfigurationRequest configurationRequest);
    Task<bool> DeleteAsync(long id);
}

public interface ICheckpointStatusService
{
    Task<PagedResult<CheckpointStatus>> GetAllAsync(PaginationParameters parameters);
    Task<CheckpointStatus?> GetByIdAsync(long id);
    Task<CheckpointStatus> CreateAsync(CheckpointStatus checkpointStatus);
    Task<CheckpointStatus?> UpdateAsync(long id, CheckpointStatus checkpointStatus);
    Task<bool> DeleteAsync(long id);
}

public interface IShipmentEventService
{
    Task<PagedResult<ShipmentEvent>> GetAllAsync(ShipmentEventParameters parameters);
}

public interface ITranslationService
{
    string GetCurrentLanguage();
}
