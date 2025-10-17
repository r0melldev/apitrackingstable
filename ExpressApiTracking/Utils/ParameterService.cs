using System.Text.Json;
using System.Text.Json.Serialization;
using Serilog;

namespace ExpressApiTracking.Utils;

public class ParameterService(IConfiguration configuration) : IParameterService
{
    public async Task<int[]> GetCountryConfig(string? countryCode = null)
    {
        var redis = Redis.GetRedisDatabase();
        var countryReferenceEntries = redis.HashGetAll("companies.countryReference");
        
        if (countryCode != null)
        {
            var redisCountry  = redis.HashGet("catalogs.country.code", countryCode);
            var country = JsonSerializer.Deserialize<Country>(redisCountry.ToString());
            if (country == null) return [];
            return [country.Id];
        }

        var countryReferenceIds = countryReferenceEntries.Select(x =>
        {
            var strCountryId = x.Name.ToString();
            int.TryParse(strCountryId, out var countryId);
            return countryId;
        }).ToArray();

        var request = new ParameterRequestList();

        foreach (var countryId in countryReferenceIds)
        {
            request.Parameters.Add(new ParameterRequest
            {
                Name = "USE_SHIPMENT_TRACKING",
                ModelType = "Country",
                ModelId = countryId
            });
        }

        var response = await GetResponse(request);

        return response.Data.Parameters
            .Where(parameter =>
                countryReferenceIds.Contains(parameter.ModelId ?? 0) &&
                parameter.Value.GetBoolean() &&
                parameter.ModelType == "Country")
            .Select(parameter => parameter.ModelId ?? 0)
            .ToArray();
    }

    public async Task<int> GetMinutesInterval()
    {
        var request = new ParameterRequestList();
        request.Parameters.Add(new ParameterRequest { Name = "INTERVAL_MINUTES_TRACKING" });

        var response = await GetResponse(request);

        var interval = response.Data.Parameters
            .FirstOrDefault()?.Value.ToString() ?? "120";
        int.TryParse(interval, out var intervalInt);

        return intervalInt;
    }

    public async Task<Dictionary<string, string>> GetEsbConfig()
    {
        var request = new ParameterRequestList();

        request.Parameters.AddRange([
            new ParameterRequest { Name = "ESB_CHECKPOINT_ENV" },
            new ParameterRequest { Name = "ESB_CONFIG_UAT" },
            new ParameterRequest { Name = "ESB_CONFIG_PROD" }
        ]);

        var response = await GetResponse(request);

        var environment = response.Data.Parameters
            .FirstOrDefault(p => p.Name == "ESB_CHECKPOINT_ENV")?.Value.ToString() ?? "UAT";

        var environmentValues = response.Data.Parameters
            .FirstOrDefault(p => p.Name == (environment == "UAT" ? "ESB_CONFIG_UAT" : "ESB_CONFIG_PROD"))
            ?.Value.Deserialize<EsbConfigValue>();

        return new Dictionary<string, string>
        {
            { "url", environmentValues?.Url ?? "" },
            { "user", environmentValues?.SiteId ?? "" },
            { "password", environmentValues?.Password ?? "" },
        };
    }

    private HttpClient GetHttpClient()
    {
        var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Add("AppKey", configuration["AUTH_MASTER_APP_KEY"] ?? "");
        return httpClient;
    }

    private async Task<ParameterResponse> GetResponse(ParameterRequestList request)
    {
        var httpClient = GetHttpClient();
        var response = await httpClient.PostAsJsonAsync(
            (configuration["API_COMPANIES_URL"] ?? "http://api_companies:8080/api") + "/parameters-values",
            request);
        var body = await response.Content.ReadAsStringAsync();
        Log.Information("Parameter response: {body}", body);
        try
        {
            return JsonSerializer.Deserialize<ParameterResponse>(body) ?? new ParameterResponse();
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new ParameterResponse();
        }
    }
}

public class ParameterRequestList
{
    [JsonPropertyName("parameters")]
    public List<ParameterRequest> Parameters { get; set; } = [];
}

public class ParameterRequest
{
    [JsonPropertyName("name")] 
    public string? Name { get; set; }

    [JsonPropertyName("model_type")]
    public string? ModelType { get; set; } = null;

    [JsonPropertyName("model_id")]
    public long? ModelId { get; set; } = null;
}

public class ParameterResponse
{
    [JsonPropertyName("data")]
    public ParameterData Data { get; set; } = new();
}

public class ParameterData
{
    [JsonPropertyName("parameters")]
    public List<Parameter> Parameters { get; set; } = new();
}

public class Parameter
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("value")]
    public JsonElement Value { get; set; }

    [JsonPropertyName("model_type")]
    public string? ModelType { get; set; }

    [JsonPropertyName("model_id")]
    public int? ModelId { get; set; }
}

public class EsbConfigValue
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("site_id")]
    public string SiteId { get; set; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;
}

public class Country
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("code")]
    public string? Code { get; set; }
    [JsonPropertyName("Name")]
    public string? Name { get; set; }
    [JsonPropertyName("timezone")]
    public string? Timezone { get; set; }
    [JsonPropertyName("hasImportService")]
    public bool? HasImportService { get; set; }
    [JsonPropertyName("isActive")]
    public bool IsActive { get; set; }
    [JsonPropertyName("isoCode")]
    public string? IsoCode { get; set; }
    [JsonPropertyName("codePhone")]
    public string? CodePhone { get; set; }
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }
    [JsonPropertyName("updatedAt")]
    public DateTime UpdatedAt { get; set; }
}