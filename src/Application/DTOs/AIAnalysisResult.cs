using System.Text.Json.Serialization;

namespace JDhunt.Application.DTOs;

public class AIAnalysisResult
{
    [JsonPropertyName("companyName")]
    public string CompanyName { get; set; } = string.Empty;

    [JsonPropertyName("roleName")]
    public string RoleName { get; set; } = string.Empty;

    [JsonPropertyName("requiredSkills")]
    public List<string> RequiredSkills { get; set; } = new();

    [JsonPropertyName("emailSubject")]
    public string EmailSubject { get; set; } = string.Empty;

    [JsonPropertyName("emailBody")]
    public string EmailBody { get; set; } = string.Empty;

    [JsonPropertyName("linkedinMessage")]
    public string LinkedInMessage { get; set; } = string.Empty;
}
