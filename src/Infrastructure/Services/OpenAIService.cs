using JDhunt.Infrastructure.AI.Providers;

namespace JDhunt.Infrastructure.Services;

/// <summary>
/// Preserved OpenAI integration class. Active implementation lives in <see cref="OpenAIProvider"/>.
/// </summary>
[Obsolete("Use OpenAIProvider via AIOrchestratorService. This class is retained for backward compatibility.")]
public class OpenAIService : OpenAIProvider
{
    public OpenAIService(
        IHttpClientFactory httpClientFactory,
        Microsoft.Extensions.Options.IOptions<Configuration.OpenAISettings> openAiSettings,
        Microsoft.Extensions.Options.IOptions<Configuration.ProviderSettings> providerSettings,
        Microsoft.Extensions.Logging.ILogger<OpenAIProvider> logger)
        : base(httpClientFactory, openAiSettings, providerSettings, logger)
    {
    }
}
