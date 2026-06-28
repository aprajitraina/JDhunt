using JDhunt.Application.DTOs;

namespace JDhunt.Application.Interfaces;

public interface IJobService
{
    Task<GenerateJobResponse> GenerateApplicationAsync(GenerateJobRequest request, CancellationToken cancellationToken = default);
}
