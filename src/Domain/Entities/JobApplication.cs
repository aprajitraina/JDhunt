namespace JDhunt.Domain.Entities;

public class JobApplication
{
    public Guid Id { get; set; }
    public string RecruiterEmail { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public string JobDescription { get; set; } = string.Empty;
    public string RequiredSkillsJson { get; set; } = "[]";
    public string EmailSubject { get; set; } = string.Empty;
    public string EmailBody { get; set; } = string.Empty;
    public string LinkedInMessage { get; set; } = string.Empty;
    public string AIProviderUsed { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = ApplicationStatus.Draft;
}
