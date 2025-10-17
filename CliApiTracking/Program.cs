// See https://aka.ms/new-console-template for more information
using System.CommandLine;
using CliApiTracking.Commands;

Console.WriteLine("Api Tracking CLI!");

RootCommand rootCommand = new ("API Tracking CLI")
{
    new SchedulerCommand(),
    new MigrationCommand(),
    new SeedCommand(),
    new RedisRefreshCommand(),
    new ShipmentEventCommand(),
    new SslTestCommand()
};

return rootCommand.Parse(args).Invoke();