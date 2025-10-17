using System.Net.Http.Headers;
using System.Security.Authentication;
using System.Security.Claims;
using ExpressApiTracking.Authentication;
using ExpressApiTracking.Data;
using ExpressApiTracking.Extensions;
using ExpressApiTracking.Infrastructure.Jsend;
using ExpressApiTracking.Infrastructure.Translation;
using ExpressApiTracking.Services;
using ExpressApiTracking.Utils;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Serilog;
using StackExchange.Redis;
using Microsoft.OpenApi.Models;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

ConnectionMultiplexer.SetFeatureFlag("preventthreadtheft", true);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .WriteTo.Console(
        outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}  {Level:u3}] {Message:lj}{NewLine}{Exception}"
    )
    .WriteTo.File(
        path: "/var/log/app.log",
        outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}  {Level:u3}] {Message:lj}{NewLine}{Exception}"
    )
    .CreateLogger();

if (ThreadPool.SetMinThreads(1000, 1000))
{
    Log.Information("Minimum threads set 1000");
}
else
{
    ThreadPool.GetMinThreads(out var workerThreads, out var completionPortThreads);
    Log.Information(
        "Minimum threads could not be set, current worker threads {WorkerThreads}, " +
        "competition threads {CompletionPortThreads}",
        workerThreads, completionPortThreads);
}

builder.Logging.ClearProviders();
builder.Logging.AddSerilog();

var connectionString =
    Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
    ?? builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(connectionString);
    options.UseLoggerFactory(null);

});

Redis.Initialize();

builder.Services.AddAuthentication("Custom")
    .AddScheme<AuthenticationSchemeOptions, CustomAuthenticationHandler>("Custom", null);

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("RequireWeatherForecastGetAll", policy =>
        policy.RequireClaim(ClaimTypes.Role, "tracking_weather_get_all"));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Express API Tracking", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Access token returned in the login service preceded by \"Bearer\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header,
            },
            new List<string>()
        }
    });
});

builder.Services.AddHttpClient();
builder.Services.AddHttpClient("EsbClient", client =>
    {
        client.DefaultRequestHeaders.Clear();
        client.DefaultRequestHeaders.ConnectionClose = true;
        client.DefaultRequestHeaders.CacheControl = CacheControlHeaderValue.Parse("no-cache");
        client.Timeout = TimeSpan.FromSeconds(30);
    })
    .ConfigurePrimaryHttpMessageHandler(() =>
    {
#pragma warning disable SYSLIB0039
        System.Net.ServicePointManager.ServerCertificateValidationCallback += (_, _, _, _) => true;
        var handler = new SocketsHttpHandler
        {
            SslOptions = new System.Net.Security.SslClientAuthenticationOptions
            {
                RemoteCertificateValidationCallback = (_, _, _, _) => true,
                EnabledSslProtocols =
                    SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12 | SslProtocols.Tls13
            }
        };
#pragma warning restore SYSLIB0039
        return handler;
    });

builder.Services.AddScoped<IParameterService, ParameterService>();
builder.Services.AddScoped<ILastShipmentCheckpointService, LastShipmentCheckpointService>();

builder.Services.AddScoped<IConfigurationService, ConfigurationService>();
builder.Services.AddScoped<ICheckpointStatusService, CheckpointStatusService>();
builder.Services.AddScoped<IShipmentEventService, ShipmentEventService>();

builder.Services.AddJsendSupport();

builder.Services.AddDataSeeding();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITranslationService, TranslationService>();

builder.Services.AddHostedService<ExpressApiTracking.Queues.Workers.ShipmentEventWorker>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseJsendExceptionHandler();

app.UseAuthorization();

app.MapControllers();

app.UseMiddleware<LanguageMiddleware>();

app.Run();