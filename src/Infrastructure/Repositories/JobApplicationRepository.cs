using JDhunt.Application.Interfaces;
using JDhunt.Domain.Entities;
using JDhunt.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JDhunt.Infrastructure.Repositories;

public class JobApplicationRepository : IJobApplicationRepository
{
    private readonly ApplicationDbContext _context;

    public JobApplicationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(JobApplication application, CancellationToken cancellationToken = default)
    {
        _context.JobApplications.Add(application);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<JobApplication?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.JobApplications
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<List<JobApplication>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.JobApplications
            .AsNoTracking()
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateStatusAsync(Guid id, string status, CancellationToken cancellationToken = default)
    {
        var application = await _context.JobApplications
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        if (application is null)
        {
            throw new KeyNotFoundException($"Application with id '{id}' was not found.");
        }

        application.Status = status;
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var application = await _context.JobApplications
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        if (application is null)
        {
            throw new KeyNotFoundException($"Application with id '{id}' was not found.");
        }

        _context.JobApplications.Remove(application);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
