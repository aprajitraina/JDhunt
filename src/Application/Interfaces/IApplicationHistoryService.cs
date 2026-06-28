using JDhunt.Application.DTOs;

namespace JDhunt.Application.Interfaces;

public interface IApplicationHistoryService
{
    Task<List<ApplicationSummaryDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ApplicationDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task UpdateStatusAsync(Guid id, string status, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<DashboardStatsDto> GetDashboardStatsAsync(CancellationToken cancellationToken = default);
}
