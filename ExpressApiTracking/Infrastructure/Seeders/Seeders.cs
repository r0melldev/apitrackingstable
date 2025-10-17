using ExpressApiTracking.Data;
using ExpressApiTracking.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpressApiTracking.Infrastructure.Seeders;

public class Seeders(ApplicationDbContext dbContext, ILogger<Seeders> logger)
{
    public async Task SeedAsync()
    {
        await SeedConfigurationsAsync();
        await SeedCheckpointStatusesAsync();
    }

    private async Task SeedConfigurationsAsync()
    {
        if (!await dbContext.Configurations.AnyAsync())
        {
            var configurations = new List<Configuration>
            {
                new()
                {
                    Parameter = "IntervalInMinutes",
                    Value = "120",
                    Regex = @"^\d+$"
                }
            };

            await dbContext.Configurations.AddRangeAsync(configurations);
            await dbContext.SaveChangesAsync();
            logger.LogInformation("Configuration Seeding complete");
        }
    }

    private async Task SeedCheckpointStatusesAsync()
    {
        if (!await dbContext.CheckpointStatuses.AnyAsync())
        {
            var statuses = new List<CheckpointStatus>
            {
                new()
                {
                    Name = "Shipment Data Received",
                    Checkpoints = ["EM", "SA"]
                },
                new()
                {
                    Name = "Picked up",
                    Checkpoints = ["PU"]
                },
                new()
                {
                    Name = "In Transit",
                    Checkpoints = ["AF", "AR", "CC", "DF", "PL", "PO", "RW", "SM", "TR"]
                },
                new()
                {
                    Name = "Clearance Event",
                    Checkpoints = ["CD", "RR", "UD"]
                },
                new()
                {
                    Name = "Customs Clearance",
                    Checkpoints = ["BN", "CR", "ES"]
                },
                new()
                {
                    Name = "Exception",
                    Checkpoints = ["BA", "CA", "CM", "CS", "DS", "HP", "IC", "MC", "MD", "MS", "ND", "NH", "OH", "RD", "RT", "SC", "SS"]
                },
                new()
                {
                    Name = "Out for Delivery",
                    Checkpoints = ["AD", "FD", "WC"]
                },
                new()
                {
                    Name = "Delivered",
                    Checkpoints = ["BR", "DD", "DL", "OK", "PD", "TP"]
                }
            };

            await dbContext.CheckpointStatuses.AddRangeAsync(statuses);
            await dbContext.SaveChangesAsync();
            logger.LogInformation("CheckpointStatus Seeding complete");
        }
    }
}