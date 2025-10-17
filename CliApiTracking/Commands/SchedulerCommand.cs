using ExpressApiTracking.Utils;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NCrontab;

namespace CliApiTracking.Commands;

public class SchedulerCommand : BaseCommand
{
    public SchedulerCommand() : base("scheduler", "Scheduler command")
    {
        SetAction(_ => ExecuteAsync());
    }

    private async Task<int> ExecuteAsync()
    {
        Redis.Initialize();

        using var host = Host.CreateDefaultBuilder()
            .ConfigureServices((_, services) => services.AddScoped<ParameterService>())
            .Build();

        using var scope = host.Services.CreateScope();
        var parameterService = scope.ServiceProvider.GetRequiredService<ParameterService>();

        var interval = await parameterService.GetMinutesInterval();

        Console.WriteLine($"Interval: {interval}");

        var cronExpression = ConvertMinutesToCronExpression(interval);

        Console.WriteLine($"Cron expression: {cronExpression}");

        if (IsCronExpressionMatchingNow(cronExpression))
        {
            Console.WriteLine("Scheduler command start...");
            await GetShipmentEventsAsync();
        }

        Console.WriteLine("Scheduler command complete");
        return 0;
    }

    internal static string ConvertMinutesToCronExpression(int minutes)
    {
        switch (minutes)
        {
            case <= 0:
                throw new ArgumentException("Minutes must be positive");
            case < 60:
                return $"*/{minutes} * * * *";
            case 60:
                return "0 * * * *";
            default:
            {
                var hours = minutes / 60;
                if (minutes % 60 != 0)
                    throw new ArgumentException("Only minutes under 60 or divisible by 60 are supported");

                return $"0 */{hours} * * *";
            }
        }
    }

    internal static bool IsCronExpressionMatchingNow(string cronExpression)
    {
        var schedule = CrontabSchedule.Parse(cronExpression);
        var now = DateTime.UtcNow;
        var nextOccurrence = schedule.GetNextOccurrence(now.AddMinutes(-1));
        return double.Abs((now - nextOccurrence).TotalMinutes) < 1;
    }
}