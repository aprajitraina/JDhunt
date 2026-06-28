using JDhunt.Application.DTOs;
using JDhunt.Application.Exceptions;
using JDhunt.Application.Interfaces;
using JDhunt.Infrastructure.AI;
using JDhunt.Infrastructure.AI.Providers;
using JDhunt.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace JDhunt.Infrastructure.AI;

public class AIOrchestratorService : IAIService
{
    private readonly OpenAIProvider _openAiProvider;
    private readonly GeminiProvider _geminiProvider;
    private readonly ProviderSettings _providerSettings;
    private readonly ILogger<AIOrchestratorService> _logger;

    public AIOrchestratorService(
        OpenAIProvider openAiProvider,
        GeminiProvider geminiProvider,
        IOptions<ProviderSettings> providerSettings,
        ILogger<AIOrchestratorService> logger)
    {
        _openAiProvider = openAiProvider;
        _geminiProvider = geminiProvider;
        _providerSettings = providerSettings.Value;
        _logger = logger;
    }

    public async Task<AIAnalysisResponse> AnalyzeJobDescriptionAsync(
        string jobDescription,
        CancellationToken cancellationToken = default)
    {
        var errors = new List<string>();

        if (_providerSettings.HasOpenAIKey)
        {
            _logger.LogInformation("Provider Selected: OpenAI");

            try
            {
                var content = await _openAiProvider.GenerateApplicationAsync(jobDescription, cancellationToken);
                _logger.LogInformation("Provider Success: OpenAI");
                return new AIAnalysisResponse
                {
                    Result = content.ToAnalysisResult(),
                    ProviderUsed = "OpenAI"
                };
            }
            catch (ProviderRequestException ex) when (ex.IsFallbackEligible && _providerSettings.HasGeminiKey)
            {
                _logger.LogWarning("OpenAI Failed - Falling back to Gemini: {Message}", ex.Message);
                errors.Add($"OpenAI: {ex.Message}");
            }
            catch (ProviderRequestException ex)
            {
                _logger.LogError(ex, "Provider Failure: OpenAI");
                errors.Add($"OpenAI: {ex.Message}");

                if (!_providerSettings.HasGeminiKey)
                {
                    throw BuildAllProvidersFailedException(errors, ex);
                }
            }
        }
        else
        {
            _logger.LogInformation("OpenAI API key not configured — skipping OpenAI provider");
        }

        if (_providerSettings.HasGeminiKey)
        {
            _logger.LogInformation("Provider Selected: Gemini");

            try
            {
                var content = await _geminiProvider.GenerateApplicationAsync(jobDescription, cancellationToken);
                _logger.LogInformation("Provider Success: Gemini");
                return new AIAnalysisResponse
                {
                    Result = content.ToAnalysisResult(),
                    ProviderUsed = "Gemini"
                };
            }
            catch (ProviderRequestException ex)
            {
                _logger.LogError(ex, "Provider Failure: Gemini");
                errors.Add($"Gemini: {ex.Message}");
                throw BuildAllProvidersFailedException(errors, ex);
            }
        }

        throw new AIProviderException(
            "No AI provider is configured. Set OpenAI:ApiKey or Gemini:ApiKey in appsettings.",
            errors);
    }

    private static AIProviderException BuildAllProvidersFailedException(
        List<string> errors,
        Exception innerException)
    {
        return new AIProviderException(
            "All configured AI providers failed to generate application content.",
            errors,
            innerException);
    }
}
