using JDhunt.Application.DTOs;

namespace JDhunt.Application.Interfaces;

public interface IAIService
{
    Task<AIAnalysisResponse> AnalyzeJobDescriptionAsync(
        string jobDescription,
        CancellationToken cancellationToken = default);
}
