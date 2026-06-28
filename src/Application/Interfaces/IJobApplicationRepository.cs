using JDhunt.Domain.Entities;

namespace JDhunt.Application.Interfaces;

public interface IJobApplicationRepository
{
    Task AddAsync(JobApplication application, CancellationToken cancellationToken = default);
    Task<JobApplication?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<JobApplication>> GetAllAsync(CancellationToken cancellationToken = default);
    Task UpdateStatusAsync(Guid id, string status, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
