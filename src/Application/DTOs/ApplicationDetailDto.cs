namespace JDhunt.Application.DTOs;

public class ApplicationDetailDto
{
    public Guid Id { get; set; }
    public string RecruiterEmail { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public string JobDescription { get; set; } = string.Empty;
    public List<string> Skills { get; set; } = new();
    public string EmailSubject { get; set; } = string.Empty;
    public string EmailBody { get; set; } = string.Empty;
    public string LinkedInMessage { get; set; } = string.Empty;
    public string AIProviderUsed { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
