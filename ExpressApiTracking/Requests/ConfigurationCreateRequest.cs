namespace ExpressApiTracking.Requests;

public class ConfigurationCreateRequest : ConfigurationRequest
{
    public required string Parameter { get; set; }
    public required string Regex { get; set; }
}