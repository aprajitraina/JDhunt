namespace JDhunt.Api.Configuration;

public class AppAuthSettings
{
    public const string SectionName = "AppAuth";

    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
