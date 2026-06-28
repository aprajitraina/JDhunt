namespace JDhunt.Api.Configuration;

public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "JDhunt";
    public string Audience { get; set; } = "JDhunt";
    public int ExpiryMinutes { get; set; } = 480;
}
