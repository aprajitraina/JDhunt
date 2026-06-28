using System.Text.Json;
using JDhunt.Application.DTOs;
using JDhunt.Application.Interfaces;
using JDhunt.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace JDhunt.Application.Services;

public class JobService : IJobService
{
    private readonly IAIService _aiService;
    private readonly IJobApplicationRepository _repository;
    private readonly ILogger<JobService> _logger;

    public JobService(
        IAIService aiService,
        IJobApplicationRepository repository,
        ILogger<JobService> logger)
    {
        _aiService = aiService;
        _repository = repository;
        _logger = logger;
    }

    public async Task<GenerateJobResponse> GenerateApplicationAsync(
        GenerateJobRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Generating application for recruiter {RecruiterEmail}", request.RecruiterEmail);

        var analysisResponse = await _aiService.AnalyzeJobDescriptionAsync(request.JobDescription, cancellationToken);
        var analysis = analysisResponse.Result;

        var application = new JobApplication
        {
            Id = Guid.NewGuid(),
            RecruiterEmail = request.RecruiterEmail,
            CompanyName = analysis.CompanyName,
            RoleName = analysis.RoleName,
            JobDescription = request.JobDescription,
            RequiredSkillsJson = JsonSerializer.Serialize(analysis.RequiredSkills),
            EmailSubject = analysis.EmailSubject,
            EmailBody = analysis.EmailBody,
            LinkedInMessage = analysis.LinkedInMessage,
            AIProviderUsed = analysisResponse.ProviderUsed,
            CreatedAt = DateTime.UtcNow,
            Status = ApplicationStatus.Draft
        };

        await _repository.AddAsync(application, cancellationToken);

        _logger.LogInformation(
            "Application Saved: {ApplicationId} for {CompanyName} via {Provider}",
            application.Id,
            application.CompanyName,
            application.AIProviderUsed);

        return new GenerateJobResponse
        {
            JobId = 0,
            CompanyName = analysis.CompanyName,
            RoleName = analysis.RoleName,
            Skills = analysis.RequiredSkills,
            EmailSubject = analysis.EmailSubject,
            EmailBody = analysis.EmailBody,
            LinkedInMessage = analysis.LinkedInMessage
        };
    }
}
