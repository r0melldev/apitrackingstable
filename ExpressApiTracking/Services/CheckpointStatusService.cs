using ExpressApiTracking.Data;
using ExpressApiTracking.Infrastructure.Jsend;
using ExpressApiTracking.Models;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace ExpressApiTracking.Services;

public class CheckpointStatusService(ApplicationDbContext context, ITranslationService translationService)
    : ICheckpointStatusService
{
    public async Task<PagedResult<CheckpointStatus>> GetAllAsync(PaginationParameters parameters)
    {
        var languageCode = translationService.GetCurrentLanguage();
        var query = context.CheckpointStatuses
            .Include(cs => cs.Translations) // Incluir las traducciones
            .AsNoTracking();

        var total = await query.CountAsync();
        var checkpointStatuses = await query
            .Skip(parameters.Offset)
            .Take(parameters.Limit)
            .ToListAsync();

        checkpointStatuses.ForEach(cs => cs.LoadTranslations(languageCode));

        return new PagedResult<CheckpointStatus>(checkpointStatuses, total);
    }

    public async Task<CheckpointStatus?> GetByIdAsync(long id)
    {
        var status = await context.CheckpointStatuses
            .Include(cs => cs.Translations) // Incluir las traducciones
            .FirstOrDefaultAsync(cs => cs.Id == id);

        if (status != null)
        {
            status.LoadTranslations(translationService.GetCurrentLanguage());
        }

        return status;
    }

    public async Task<CheckpointStatus> CreateAsync(CheckpointStatus checkpointStatus)
    {
        context.CheckpointStatuses.Add(checkpointStatus);
        await context.SaveChangesAsync();
        return checkpointStatus;
    }

    public async Task<CheckpointStatus?> UpdateAsync(long id, CheckpointStatus checkpointStatus)
    {
        var existing = await context.CheckpointStatuses.FindAsync(id);
        if (existing == null) return null;

        context.Entry(existing).CurrentValues.SetValues(new
        {
            name = checkpointStatus.Name,
            checkpoints = checkpointStatus.Checkpoints,
            updatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(long id)
    {
        var status = await context.CheckpointStatuses.FindAsync(id);
        if (status == null) return false;

        context.CheckpointStatuses.Remove(status);
        await context.SaveChangesAsync();
        return true;
    }
}