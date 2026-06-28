using JDhunt.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JDhunt.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<JobApplication> JobApplications => Set<JobApplication>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<JobApplication>(entity =>
        {
            entity.ToTable("JobApplications");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RecruiterEmail).IsRequired().HasMaxLength(256);
            entity.Property(e => e.CompanyName).IsRequired().HasMaxLength(256);
            entity.Property(e => e.RoleName).IsRequired().HasMaxLength(256);
            entity.Property(e => e.JobDescription).IsRequired();
            entity.Property(e => e.RequiredSkillsJson).IsRequired();
            entity.Property(e => e.EmailSubject).IsRequired().HasMaxLength(500);
            entity.Property(e => e.EmailBody).IsRequired();
            entity.Property(e => e.LinkedInMessage).IsRequired();
            entity.Property(e => e.AIProviderUsed).IsRequired().HasMaxLength(50);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50);

            entity.HasIndex(e => e.CreatedAt);
            entity.HasIndex(e => e.Status);
        });
    }
}
