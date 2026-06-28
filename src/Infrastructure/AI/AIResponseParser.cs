using System.Text.Json;
using JDhunt.Application.DTOs;

namespace JDhunt.Infrastructure.AI;

public static class AIResponseParser
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static GeneratedContent Parse(string jsonContent, string providerName)
    {
        if (string.IsNullOrWhiteSpace(jsonContent))
        {
            throw new ProviderRequestException(
                providerName,
                $"{providerName} returned an empty response.");
        }

        var content = ExtractJsonPayload(jsonContent);

        var result = JsonSerializer.Deserialize<GeneratedContent>(content, JsonOptions);

        if (result is null)
        {
            throw new ProviderRequestException(
                providerName,
                $"Failed to parse {providerName} response.");
        }

        return result;
    }

    private static string ExtractJsonPayload(string raw)
    {
        var trimmed = raw.Trim();

        if (trimmed.StartsWith("```", StringComparison.Ordinal))
        {
            var firstNewLine = trimmed.IndexOf('\n');
            if (firstNewLine >= 0)
            {
                trimmed = trimmed[(firstNewLine + 1)..];
            }

            var closingFence = trimmed.LastIndexOf("```", StringComparison.Ordinal);
            if (closingFence >= 0)
            {
                trimmed = trimmed[..closingFence];
            }
        }

        return trimmed.Trim();
    }
}
