-- JDhunt Phase 1 - SQLite schema
-- EF Core migrations apply this automatically on startup.
-- Use this script for manual setup if needed.

CREATE TABLE IF NOT EXISTS Jobs (
    Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    RecruiterEmail TEXT NOT NULL,
    CompanyName TEXT NOT NULL,
    RoleName TEXT NOT NULL,
    JobDescription TEXT NOT NULL,
    CreatedOn TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Applications (
    Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    JobId INTEGER NOT NULL,
    EmailSubject TEXT NOT NULL,
    EmailBody TEXT NOT NULL,
    LinkedInMessage TEXT NOT NULL,
    CreatedOn TEXT NOT NULL,
    FOREIGN KEY (JobId) REFERENCES Jobs(Id) ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS IX_Applications_JobId ON Applications(JobId);
