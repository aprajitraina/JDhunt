-- JDhunt Phase 1 - SQL Server schema
-- Run against your SQL Server database when Database:UseSqlite is false

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Jobs')
BEGIN
    CREATE TABLE Jobs (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        RecruiterEmail NVARCHAR(256) NOT NULL,
        CompanyName NVARCHAR(256) NOT NULL,
        RoleName NVARCHAR(256) NOT NULL,
        JobDescription NVARCHAR(MAX) NOT NULL,
        CreatedOn DATETIME2 NOT NULL
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Applications')
BEGIN
    CREATE TABLE Applications (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        JobId INT NOT NULL,
        EmailSubject NVARCHAR(500) NOT NULL,
        EmailBody NVARCHAR(MAX) NOT NULL,
        LinkedInMessage NVARCHAR(MAX) NOT NULL,
        CreatedOn DATETIME2 NOT NULL,
        CONSTRAINT FK_Applications_Jobs FOREIGN KEY (JobId) REFERENCES Jobs(Id) ON DELETE CASCADE
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Applications_JobId' AND object_id = OBJECT_ID('Applications'))
BEGIN
    CREATE INDEX IX_Applications_JobId ON Applications(JobId);
END
GO
