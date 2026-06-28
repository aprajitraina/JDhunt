using System.Text.Json;
using JDhunt.Application.DTOs;
using JDhunt.Application.Interfaces;
using JDhunt.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace JDhunt.Application.Services;

public class ApplicationHistoryService : IApplicationHistoryService
{
    private readonly IJobApplicationRepository _repository;
    private readonly ILogger<ApplicationHistoryService> _logger;

    public ApplicationHistoryService(
        IJobApplicationRepository repository,
        ILogger<ApplicationHistoryService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<List<ApplicationSummaryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var applications = await _repository.GetAllAsync(cancellationToken);

        _logger.LogInformation("Application Retrieved: {Count} applications", applications.Count);

        return applications
            .OrderByDescending(a => a.CreatedAt)
            .Select(MapToSummary)
            .ToList();
    }

    public async Task<ApplicationDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var application = await _repository.GetByIdAsync(id, cancellationToken);

        if (application is null)
        {
            return null;
        }

        _logger.LogInformation("Application Retrieved: {ApplicationId}", id);

        return MapToDetail(application);
    }

    public async Task UpdateStatusAsync(Guid id, string status, CancellationToken cancellationToken = default)
    {
        if (!ApplicationStatus.IsValid(status))
        {
            throw new ArgumentException($"Invalid status '{status}'.", nameof(status));
        }

        await _repository.UpdateStatusAsync(id, status, cancellationToken);

        _logger.LogInformation("Status Updated: {ApplicationId} -> {Status}", id, status);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _repository.DeleteAsync(id, cancellationToken);

        _logger.LogInformation("Application Deleted: {ApplicationId}", id);
    }

    public async Task<DashboardStatsDto> GetDashboardStatsAsync(CancellationToken cancellationToken = default)
    {
        var applications = await _repository.GetAllAsync(cancellationToken);

        return new DashboardStatsDto
        {
            TotalApplications = applications.Count,
            Draft = applications.Count(a => a.Status == ApplicationStatus.Draft),
            Applied = applications.Count(a => a.Status == ApplicationStatus.Applied),
            Interview = applications.Count(a => a.Status == ApplicationStatus.Interview),
            Rejected = applications.Count(a => a.Status == ApplicationStatus.Rejected),
            Offer = applications.Count(a => a.Status == ApplicationStatus.Offer)
        };
    }

    private static ApplicationSummaryDto MapToSummary(JobApplication application) => new()
    {
        Id = application.Id,
        CompanyName = application.CompanyName,
        RoleName = application.RoleName,
        Status = application.Status,
        CreatedAt = application.CreatedAt
    };

    private static ApplicationDetailDto MapToDetail(JobApplication application)
    {
        List<string> skills;

        try
        {
            skills = JsonSerializer.Deserialize<List<string>>(application.RequiredSkillsJson) ?? [];
        }
        catch
        {
            skills = [];
        }

        return new ApplicationDetailDto
        {
            Id = application.Id,
            RecruiterEmail = application.RecruiterEmail,
            CompanyName = application.CompanyName,
            RoleName = application.RoleName,
            JobDescription = application.JobDescription,
            Skills = skills,
            EmailSubject = application.EmailSubject,
            EmailBody = application.EmailBody,
            LinkedInMessage = application.LinkedInMessage,
            AIProviderUsed = application.AIProviderUsed,
            Status = application.Status,
            CreatedAt = application.CreatedAt
        };
    }
}
