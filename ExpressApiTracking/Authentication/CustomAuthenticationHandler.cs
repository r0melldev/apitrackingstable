using System.Security.Authentication;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using ExpressApiTracking.Utils;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Serilog;
using StackExchange.Redis;

namespace ExpressApiTracking.Authentication;

public class CustomAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        try
        {
            if (!Request.Headers.TryGetValue("Authorization", out var value))
                throw new AuthenticationException("Auth header not found.");

            var authHeader = value.ToString();
            if (!authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                throw new AuthenticationException("Bearer token not found in headers.");

            var token = authHeader.Substring("Bearer ".Length).Trim();
            var redis = Redis.GetRedisDatabase();

            Log.Information("Bearer Token: {token}", token);
            var redisValue = await redis.StringGetAsync($"security.token:{token}");

            if (!redisValue.HasValue)
                throw new AuthenticationException("Token not found in redis.");
            
            #pragma warning disable CA1869
            var userSession = JsonSerializer.Deserialize<UserSession>(
                redisValue.ToString(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );
            #pragma warning restore CA1869

            if (userSession == null)
                throw new AuthenticationException("invalid User data");
            
            Log.Information("user data: {User}" , JsonSerializer.Serialize(userSession));

            var claims = new List<Claim>
            {
                new (ClaimTypes.Name, userSession.Name),
                new (ClaimTypes.NameIdentifier, userSession.Id.ToString()),
                new ("model_type", userSession.ModelType),
                new ("model_id", userSession.ModelId.ToString()),
                new ("is_active", userSession.IsActive.ToString()),
                new ("auth_type", userSession.AuthType),
                new ("language_id", userSession.LanguageId.ToString()),
            };
            if (!string.IsNullOrEmpty(userSession.Username))
                claims.Add(new Claim("username", userSession.Username));

            if (!string.IsNullOrEmpty(userSession.Session?.CompanyCountryId?.ToString()))
                claims.Add(new Claim("company_country_id", userSession.Session.CompanyCountryId.ToString() ?? ""));
            if (!string.IsNullOrEmpty(userSession.Session?.CompanyId?.ToString()))
                claims.Add(new Claim("company_id", userSession.Session.CompanyId.ToString() ?? ""));
            if (!string.IsNullOrEmpty(userSession.Session?.CountryId?.ToString()))
                claims.Add(new Claim("country_id",  userSession.Session.CountryId.ToString() ?? ""));
            if (!string.IsNullOrEmpty(userSession.Session?.LocationId?.ToString()))
                claims.Add(new Claim("location_id",  userSession.Session.LocationId.ToString() ?? ""));
            if (!string.IsNullOrEmpty(userSession.Session?.Locale))
                claims.Add(new Claim("locale",  userSession.Session.Locale ?? ""));
            if (!string.IsNullOrEmpty(userSession.Session?.GmtOffset))
                claims.Add(new Claim("gmt_offset",  userSession.Session.GmtOffset ?? ""));

            claims.AddRange(userSession.Permissions.Select(permission => new Claim(ClaimTypes.Role, permission)));

            if (!string.IsNullOrEmpty(userSession.Email))
                claims.Add(new Claim(ClaimTypes.Email, userSession.Email));

            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return AuthenticateResult.Success(ticket);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Authentication Error");
            return AuthenticateResult.Fail("Authentication Error");
        }
    }
}