using JDhunt.Application.Interfaces;
using JDhunt.Application.Services;
using JDhunt.Infrastructure.AI;
using JDhunt.Infrastructure.AI.Providers;
using JDhunt.Infrastructure.Configuration;
using JDhunt.Infrastructure.Data;
using JDhunt.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace JDhunt.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=jobassistant.db";

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(connectionString));

        services.Configure<OpenAISettings>(configuration.GetSection(OpenAISettings.SectionName));
        services.Configure<GeminiSettings>(configuration.GetSection(GeminiSettings.SectionName));
        services.Configure<ProviderSettings>(options =>
        {
            options.OpenAIApiKey = configuration["OpenAI:ApiKey"] ?? string.Empty;
            options.GeminiApiKey = configuration["Gemini:ApiKey"] ?? string.Empty;
        });

        services.AddHttpClient(OpenAIProvider.HttpClientName);
        services.AddHttpClient(GeminiProvider.HttpClientName);

        services.AddScoped<OpenAIProvider>();
        services.AddScoped<GeminiProvider>();
        services.AddScoped<IAIService, AIOrchestratorService>();

        services.AddScoped<IJobApplicationRepository, JobApplicationRepository>();
        services.AddScoped<IJobService, JobService>();
        services.AddScoped<IApplicationHistoryService, ApplicationHistoryService>();

        return services;
    }
}
