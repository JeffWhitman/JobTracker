/* ============================================================================
   Job Tracker — Step 1 of 3: create the database and the tables
   ----------------------------------------------------------------------------
   Run this in SQL Server Management Studio (SSMS), connected with Windows
   authentication as yourself (you are the admin for setup; the APP will use
   its own least-privilege login from step 2).

   Two tables:
     dbo.JobApplications  - one row per job application
     dbo.InterviewEvents  - child rows: interviews for an application.
                            ON DELETE CASCADE means deleting an application
                            deletes its interviews with it.

   Safe to re-run: it only creates things that do not already exist.
   ============================================================================ */

IF DB_ID(N'JobTrackerDb') IS NULL
BEGIN
    CREATE DATABASE JobTrackerDb;
    PRINT 'Database JobTrackerDb created.';
END
ELSE
    PRINT 'Database JobTrackerDb already exists.';
GO

USE JobTrackerDb;
GO

IF OBJECT_ID(N'dbo.JobApplications', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.JobApplications
    (
        Id               INT IDENTITY(1,1) NOT NULL
                         CONSTRAINT PK_JobApplications PRIMARY KEY,
        Company          NVARCHAR(100) NOT NULL,
        RoleTitle        NVARCHAR(100) NOT NULL,
        Location         NVARCHAR(100) NULL,
        WorkMode         NVARCHAR(20)  NOT NULL
                         CONSTRAINT DF_JobApplications_WorkMode DEFAULT (N'Remote')
                         CONSTRAINT CK_JobApplications_WorkMode
                             CHECK (WorkMode IN (N'Remote', N'Hybrid', N'Onsite')),
        SalaryMin        INT           NULL
                         CONSTRAINT CK_JobApplications_SalaryMin CHECK (SalaryMin >= 0),
        SalaryMax        INT           NULL
                         CONSTRAINT CK_JobApplications_SalaryMax CHECK (SalaryMax >= 0),
        Status           NVARCHAR(20)  NOT NULL
                         CONSTRAINT DF_JobApplications_Status DEFAULT (N'Applied')
                         CONSTRAINT CK_JobApplications_Status
                             CHECK (Status IN (N'Applied', N'Interviewing', N'Offer',
                                               N'Rejected', N'Closed')),
        AppliedDate      DATE          NOT NULL
                         CONSTRAINT DF_JobApplications_AppliedDate
                             DEFAULT (CAST(GETDATE() AS DATE)),
        PostingUrl       NVARCHAR(500) NULL,
        ContactName      NVARCHAR(100) NULL,
        ContactEmail     NVARCHAR(100) NULL,
        NextFollowUpDate DATE          NULL,
        Notes            NVARCHAR(1000) NULL,
        CONSTRAINT CK_JobApplications_SalaryRange
            CHECK (SalaryMin IS NULL OR SalaryMax IS NULL OR SalaryMin <= SalaryMax)
    );
    PRINT 'Table dbo.JobApplications created.';
END
ELSE
    PRINT 'Table dbo.JobApplications already exists.';
GO

IF OBJECT_ID(N'dbo.InterviewEvents', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.InterviewEvents
    (
        Id               INT IDENTITY(1,1) NOT NULL
                         CONSTRAINT PK_InterviewEvents PRIMARY KEY,
        JobApplicationId INT           NOT NULL
                         CONSTRAINT FK_InterviewEvents_JobApplications
                             REFERENCES dbo.JobApplications (Id)
                             ON DELETE CASCADE,
        InterviewDate    DATETIME2     NOT NULL,
        InterviewType    NVARCHAR(30)  NOT NULL
                         CONSTRAINT DF_InterviewEvents_InterviewType DEFAULT (N'Video')
                         CONSTRAINT CK_InterviewEvents_InterviewType
                             CHECK (InterviewType IN (N'Phone screen', N'Video', N'On-site',
                                                      N'Technical', N'Panel', N'Recruiter call')),
        Interviewer      NVARCHAR(100) NULL,
        Notes            NVARCHAR(1000) NULL
    );
    PRINT 'Table dbo.InterviewEvents created.';
END
ELSE
    PRINT 'Table dbo.InterviewEvents already exists.';
GO

/* Helpful indexes for the dashboard / follow-ups queries. */
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = N'IX_JobApplications_NextFollowUpDate'
                 AND object_id = OBJECT_ID(N'dbo.JobApplications'))
BEGIN
    CREATE INDEX IX_JobApplications_NextFollowUpDate
        ON dbo.JobApplications (NextFollowUpDate);
    PRINT 'Index IX_JobApplications_NextFollowUpDate created.';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = N'IX_InterviewEvents_JobApplicationId_InterviewDate'
                 AND object_id = OBJECT_ID(N'dbo.InterviewEvents'))
BEGIN
    CREATE INDEX IX_InterviewEvents_JobApplicationId_InterviewDate
        ON dbo.InterviewEvents (JobApplicationId, InterviewDate);
    PRINT 'Index IX_InterviewEvents_JobApplicationId_InterviewDate created.';
END
GO

PRINT 'Step 1 done. Next run 02_CreateLoginUserRole.sql';
GO
