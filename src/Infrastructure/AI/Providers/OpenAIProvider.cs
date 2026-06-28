using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using JDhunt.Application.DTOs;
using JDhunt.Application.Interfaces;
using JDhunt.Infrastructure.AI;
using JDhunt.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace JDhunt.Infrastructure.AI.Providers;

public class OpenAIProvider : IAIProvider
{
    public const string HttpClientName = "OpenAI";

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly OpenAISettings _openAiSettings;
    private readonly ProviderSettings _providerSettings;
    private readonly ILogger<OpenAIProvider> _logger;

    public string ProviderName => "OpenAI";

    public bool IsConfigured => _providerSettings.HasOpenAIKey;

    public OpenAIProvider(
        IHttpClientFactory httpClientFactory,
        IOptions<OpenAISettings> openAiSettings,
        IOptions<ProviderSettings> providerSettings,
        ILogger<OpenAIProvider> logger)
    {
        _httpClientFactory = httpClientFactory;
        _openAiSettings = openAiSettings.Value;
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
                "OpenAI API key is not configured.",
                isFallbackEligible: true);
        }

        var prompt = PromptBuilder.BuildApplicationPrompt(jobDescription);
        var client = _httpClientFactory.CreateClient(HttpClientName);

        var requestBody = new
        {
            model = _openAiSettings.Model,
            messages = new[]
            {
                new { role = "system", content = "You are a helpful assistant that returns only valid JSON." },
                new { role = "user", content = prompt }
            },
            max_tokens = _openAiSettings.MaxTokens,
            temperature = 0.7,
            response_format = new { type = "json_object" }
        };

        var json = JsonSerializer.Serialize(requestBody);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions")
        {
            Content = content
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _providerSettings.OpenAIApiKey);

        _logger.LogInformation("Sending job description to OpenAI model {Model}", _openAiSettings.Model);

        HttpResponseMessage response;
        string responseBody;

        try
        {
            response = await client.SendAsync(request, cancellationToken);
            responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning(ex, "OpenAI request timed out");
            throw new ProviderRequestException(ProviderName, "OpenAI request timed out.", innerException: ex);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "OpenAI network error");
            throw new ProviderRequestException(ProviderName, "OpenAI network error.", innerException: ex);
        }

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("OpenAI API error: {StatusCode} - {Body}", response.StatusCode, responseBody);

            var isFallbackEligible = ProviderRequestException.IsFallbackEligibleStatusCode(response.StatusCode);
            throw new ProviderRequestException(
                ProviderName,
                $"OpenAI API request failed: {response.StatusCode}",
                response.StatusCode,
                isFallbackEligible);
        }

        using var document = JsonDocument.Parse(responseBody);
        var messageContent = document.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();

        var result = AIResponseParser.Parse(messageContent ?? string.Empty, ProviderName);

        _logger.LogInformation(
            "OpenAI Provider Success for {CompanyName} - {RoleName}",
            result.CompanyName,
            result.RoleName);

        return result;
    }
}
