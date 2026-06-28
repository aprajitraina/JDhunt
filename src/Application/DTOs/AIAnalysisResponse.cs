namespace JDhunt.Application.DTOs;

public class AIAnalysisResponse
{
    public AIAnalysisResult Result { get; set; } = new();
    public string ProviderUsed { get; set; } = string.Empty;
}
