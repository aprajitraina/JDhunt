namespace JDhunt.Infrastructure.Configuration;

public class ProviderSettings
{
    public string OpenAIApiKey { get; set; } = string.Empty;

    public string GeminiApiKey { get; set; } = string.Empty;

    public bool HasOpenAIKey => !string.IsNullOrWhiteSpace(OpenAIApiKey);

    public bool HasGeminiKey => !string.IsNullOrWhiteSpace(GeminiApiKey);
}
