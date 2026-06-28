using System.Net;
using System.Text;
using System.Text.Json;
using JDhunt.Application.DTOs;
using JDhunt.Application.Interfaces;
using JDhunt.Infrastructure.AI;
using JDhunt.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace JDhunt.Infrastructure.AI.Providers;

public class GeminiProvider : IAIProvider
{
    public const string HttpClientName = "Gemini";

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly GeminiSettings _geminiSettings;
    private readonly ProviderSettings _providerSettings;
    private readonly ILogger<GeminiProvider> _logger;

    public string ProviderName => "Gemini";

    public bool IsConfigured => _providerSettings.HasGeminiKey;

    public GeminiProvider(
        IHttpClientFactory httpClientFactory,
        IOptions<GeminiSettings> geminiSettings,
        IOptions<ProviderSettings> providerSettings,
        ILogger<GeminiProvider> logger)
    {
        _httpClientFactory = httpClientFactory;
        _geminiSettings = geminiSettings.Value;
        _providerSettings = providerSettings.Value;
        _logger = logger;
    }

    public async Task<GeneratedContent> GenerateApplicationAsync(
        string jobDescription,
        CancellationToken cancellationToken = default)
    {
        if (!IsConfigured)
        {
            throw new ProviderRequestException(
                ProviderName,
                "Gemini API key is not configured.",
                isFallbackEligible: false);
        }

        var prompt = PromptBuilder.BuildApplicationPrompt(jobDescription);
        var client = _httpClientFactory.CreateClient(HttpClientName);

        var endpoint =
            $"https://generativelanguage.googleapis.com/v1beta/models/{_geminiSettings.Model}:generateContent?key={_providerSettings.GeminiApiKey}";

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            },
            generationConfig = new
            {
                responseMimeType = "application/json",
                temperature = 0.7
            }
        };

        var json = JsonSerializer.Serialize(requestBody);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint) { Content = content };

        _logger.LogInformation("Sending job description to Gemini model {Model}", _geminiSettings.Model);

        HttpResponseMessage response;
        string responseBody;

        try
        {
            response = await client.SendAsync(request, cancellationToken);
            responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning(ex, "Gemini request timed out");
            throw new ProviderRequestException(ProviderName, "Gemini request timed out.", innerException: ex);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Gemini network error");
            throw new ProviderRequestException(ProviderName, "Gemini network error.", innerException: ex);
        }

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("Gemini API error: {StatusCode} - {Body}", response.StatusCode, responseBody);
            throw new ProviderRequestException(
                ProviderName,
                $"Gemini API request failed: {response.StatusCode}",
                response.StatusCode,
                ProviderRequestException.IsFallbackEligibleStatusCode(response.StatusCode));
        }

        using var document = JsonDocument.Parse(responseBody);
        var messageContent = document.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        var result = AIResponseParser.Parse(messageContent ?? string.Empty, ProviderName);

        _logger.LogInformation(
            "Gemini Provider Success for {CompanyName} - {RoleName}",
            result.CompanyName,
            result.RoleName);

        return result;
    }
}
