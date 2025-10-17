namespace ExpressApiTracking.Utils;

public interface IParameterService
{
    Task<int[]> GetCountryConfig(string? countryCode = null);
    Task<Dictionary<string, string>> GetEsbConfig();
}