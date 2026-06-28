using JDhunt.Application.DTOs;

namespace JDhunt.Application.Interfaces;

public interface IAIProvider
{
    string ProviderName { get; }

    bool IsConfigured { get; }

    Task<GeneratedContent> GenerateApplicationAsync(
        string jobDescription,
        CancellationToken cancellationToken = default);
}
