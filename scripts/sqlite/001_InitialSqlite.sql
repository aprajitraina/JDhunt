-- JDhunt - SQLite JobApplications schema
CREATE TABLE IF NOT EXISTS JobApplications (
    Id TEXT NOT NULL PRIMARY KEY,
    RecruiterEmail TEXT NOT NULL,
    CompanyName TEXT NOT NULL,
    RoleName TEXT NOT NULL,
    JobDescription TEXT NOT NULL,
    RequiredSkillsJson TEXT NOT NULL,
    EmailSubject TEXT NOT NULL,
    EmailBody TEXT NOT NULL,
    LinkedInMessage TEXT NOT NULL,
    AIProviderUsed TEXT NOT NULL,
    CreatedAt TEXT NOT NULL,
    Status TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS IX_JobApplications_CreatedAt ON JobApplications(CreatedAt);
CREATE INDEX IF NOT EXISTS IX_JobApplications_Status ON JobApplications(Status);
