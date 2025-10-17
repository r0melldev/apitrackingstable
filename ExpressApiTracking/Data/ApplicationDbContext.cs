using System.Text.Json;
using ExpressApiTracking.Models;
using ExpressApiTracking.Utils;
using Microsoft.EntityFrameworkCore;

namespace ExpressApiTracking.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Configuration> Configurations { get; set; }
    public DbSet<CheckpointStatus> CheckpointStatuses { get; set; }
    public DbSet<CheckpointStatusTranslation> Translations { get; set; }
    public DbSet<ShipmentEvent> ShipmentEvents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes()
                     .Where(t => typeof(BaseEntity).IsAssignableFrom(t.ClrType)))
        {
            modelBuilder.Entity(entityType.ClrType)
                .Property(nameof(BaseEntity.CreatedAt))
                .HasDefaultValueSql("GETUTCDATE()");

            modelBuilder.Entity(entityType.ClrType)
                .Property(nameof(BaseEntity.UpdatedAt))
                .HasDefaultValueSql("GETUTCDATE()");
        }

        modelBuilder.Entity<CheckpointStatus>()
            .Property(e => e.Checkpoints)
            .HasConversion(
                v => string.Join(',', v),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries));

        modelBuilder.Entity<CheckpointStatus>()
            .HasMany(e => e.Translations)
            .WithOne()
            .HasForeignKey(t => t.CheckpointStatusId)
            .HasPrincipalKey(e => e.Id)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CheckpointStatusTranslation>()
            .HasIndex(t => new { t.CheckpointStatusId });

        modelBuilder.Entity<CheckpointStatusTranslation>()
            .HasIndex(t => t.LanguageCode);

        modelBuilder.Entity<CheckpointStatusTranslation>()
            .HasIndex(t => t.FieldName);

        modelBuilder.Entity<CheckpointStatusTranslation>()
            .HasIndex(t => new { t.CheckpointStatusId, t.LanguageCode, t.FieldName })
            .IsUnique();

        modelBuilder.Entity<ShipmentEvent>()
            .HasIndex(t => t.ShipmentId);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var result = await base.SaveChangesAsync(cancellationToken);
        string[] entitiesTracking = ["CheckpointStatus"];

        ChangeTracker.DetectChanges();

        var entries = ChangeTracker.Entries();

        var redis = Redis.GetRedisDatabase();
        var tasks = (from entry in entries where entitiesTracking.Contains(entry.Entity.GetType().Name) 
            select redis.StreamAddAsync($"streamCompute.tracking.{entry.Entity.GetType().Name}", "message",
                JsonSerializer.Serialize(entry.Entity)))
            .Cast<Task>().ToList();

        await Task.WhenAll(tasks);
        return result;
    }
}