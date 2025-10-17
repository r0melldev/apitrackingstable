namespace ExpressApiTracking.Authentication;

using System.Text.Json.Serialization;

public class UserSession
{
    [JsonPropertyName("name")]
    public required string Name { get; set; }
    
    [JsonPropertyName("model_type")]
    public required string ModelType { get; set; }
    
    [JsonPropertyName("model_id")]
    public int ModelId { get; set; }
    
    [JsonPropertyName("is_active")]
    public bool IsActive { get; set; }
    
    [JsonPropertyName("auth_type")]
    public required string AuthType { get; set; }
    
    [JsonPropertyName("language_id")]
    public int LanguageId { get; set; }
    
    [JsonPropertyName("email")]
    public string? Email { get; set; }
    
    [JsonPropertyName("id")]
    public int Id { get; set; }
    
    [JsonPropertyName("username")]
    public string? Username { get; set; }
    
    [JsonPropertyName("permissions")]
    public required List<string> Permissions { get; set; }
    
    [JsonPropertyName("role")]
    public Role? Role { get; set; }
    
    [JsonPropertyName("session")]
    public SessionInfo? Session { get; set; }
}

public class Role
{
    [JsonPropertyName("company_country_id")]
    public int CompanyCountryId { get; set; }
    
    [JsonPropertyName("role_type")]
    public required RoleType RoleType { get; set; }
}

public class RoleType
{
    [JsonPropertyName("level")]
    public int Level { get; set; }
}

public class SessionInfo
{
    [JsonPropertyName("installation_id")]
    public int? InstallationId { get; set; }
    
    [JsonPropertyName("status")]
    public string? Status { get; set; }
    
    [JsonPropertyName("locale")]
    public required string Locale { get; set; }
    
    [JsonPropertyName("last_activity")]
    public DateTime? LastActivity { get; set; }
    
    [JsonPropertyName("user_agent")]
    public string? UserAgent { get; set; }
    
    [JsonPropertyName("gmt_offset")]
    public string? GmtOffset { get; set; }
    
    [JsonPropertyName("user_id")]
    public int? UserId { get; set; }
    
    [JsonPropertyName("updated_at")]
    public DateTime? UpdatedAt { get; set; }
    
    [JsonPropertyName("created_at")]
    public DateTime? CreatedAt { get; set; }
    
    [JsonPropertyName("id")]
    public int? Id { get; set; }
    
    [JsonPropertyName("country_id")]
    public int? CountryId { get; set; }
    
    [JsonPropertyName("company_id")]
    public int? CompanyId { get; set; }
    
    [JsonPropertyName("company_country_id")]
    public int? CompanyCountryId { get; set; }
    
    [JsonPropertyName("location_id")]
    public int? LocationId { get; set; }
    
    [JsonPropertyName("company_country_currency_id")]
    public int? CompanyCountryCurrencyId { get; set; }
    
    [JsonPropertyName("location_employee_id")]
    public int? LocationEmployeeId { get; set; }
}