/* ============================================================================
   Job Tracker — Step 3 of 3: seed fictional applications and interviews
   ----------------------------------------------------------------------------
   ALL companies, people, and postings below are made up for practice.
   No real applications, no real employers. Replace them with your own
   entries once the app is running (or delete them — Admin can).

   Dates are relative to today (DATEADD from GETDATE()), so the dashboard
   always shows a realistic mix: recent applications, an interview coming
   up, and follow-ups due. Safe to re-run: it only seeds an empty table.
   ============================================================================ */

USE JobTrackerDb;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.JobApplications)
BEGIN
    INSERT INTO dbo.JobApplications
        (Company, RoleTitle, Location, WorkMode, SalaryMin, SalaryMax, Status,
         AppliedDate, PostingUrl, ContactName, ContactEmail, NextFollowUpDate, Notes)
    VALUES
        (N'Bluebird Logistics', N'.NET Application Developer', N'Remote (US)', N'Remote',
         80000, 90000, N'Interviewing',
         DATEADD(DAY, -12, CAST(GETDATE() AS DATE)),
         N'https://example.com/jobs/bluebird-dotnet-developer',
         N'Priya Nair', N'priya.nair@example.com',
         DATEADD(DAY, 2, CAST(GETDATE() AS DATE)),
         N'Legacy MVC maintenance plus new APIs. Recruiter call went well.'),
        (N'CedarWorks Studio', N'Software Engineer, Web', N'Nashville, TN', N'Hybrid',
         75000, 85000, N'Applied',
         DATEADD(DAY, -5, CAST(GETDATE() AS DATE)),
         N'https://example.com/jobs/cedarworks-software-engineer',
         NULL, NULL,
         DATEADD(DAY, -1, CAST(GETDATE() AS DATE)),
         N'Applied through their careers page. Follow up if no word this week.'),
        (N'Delta Pine Consulting', N'Application Engineer', N'Remote (US)', N'Remote',
         85000, 95000, N'Applied',
         DATEADD(DAY, -3, CAST(GETDATE() AS DATE)),
         N'https://example.com/jobs/deltapine-application-engineer',
         N'Marcus Webb', N'marcus.webb@example.com',
         DATEADD(DAY, 6, CAST(GETDATE() AS DATE)),
         N'Healthcare clients. Emphasized reading existing code and delivering to production.'),
        (N'Everline Financial', N'.NET Developer, Internal Tools', N'Franklin, TN', N'Hybrid',
         90000, 105000, N'Interviewing',
         DATEADD(DAY, -20, CAST(GETDATE() AS DATE)),
         N'https://example.com/jobs/everline-dotnet-developer',
         N'Sarah Lindqvist', N'sarah.lindqvist@example.com',
         DATEADD(DAY, 1, CAST(GETDATE() AS DATE)),
         N'Phone screen done. Panel interview next; prepare SQL Server security examples.'),
        (N'Fairhaven Health IT', N'Software Developer', N'Remote (US)', N'Remote',
         78000, 88000, N'Rejected',
         DATEADD(DAY, -34, CAST(GETDATE() AS DATE)),
         NULL,
         N'Tom Okafor', N'tom.okafor@example.com',
         NULL,
         N'Kind rejection email. Role went to an internal candidate. Keep the contact.'),
        (N'Granite Peak Systems', N'Full Stack .NET Developer', N'Knoxville, TN', N'Onsite',
         82000, 92000, N'Closed',
         DATEADD(DAY, -48, CAST(GETDATE() AS DATE)),
         N'https://example.com/jobs/granitepeak-fullstack',
         NULL, NULL,
         NULL,
         N'Posting closed before review finished. Closed here for the record.'),
        (N'Harborlight Media', N'Web Application Developer', N'Remote (US)', N'Remote',
         70000, 80000, N'Applied',
         DATEADD(DAY, -1, CAST(GETDATE() AS DATE)),
         N'https://example.com/jobs/harborlight-web-developer',
         N'June Park', N'june.park@example.com',
         DATEADD(DAY, 9, CAST(GETDATE() AS DATE)),
         N'Small team, Bootstrap and jQuery heavy. Good fit for existing skills.'),
        (N'Acme Widgets Inc', N'Legacy Systems Developer', N'Springfield, TN', N'Hybrid',
         68000, 76000, N'Offer',
         DATEADD(DAY, -40, CAST(GETDATE() AS DATE)),
         NULL,
         N'Walter Briggs', N'walter.briggs@example.com',
         DATEADD(DAY, 3, CAST(GETDATE() AS DATE)),
         N'Practice offer row so the dashboard shows every status. Not real.');

    PRINT 'Seeded 8 fictional applications.';
END
ELSE
    PRINT 'JobApplications table already has rows; seed skipped.';
GO

IF NOT EXISTS (SELECT 1 FROM dbo.InterviewEvents)
BEGIN
    INSERT INTO dbo.InterviewEvents
        (JobApplicationId, InterviewDate, InterviewType, Interviewer, Notes)
    SELECT Id, DATEADD(MINUTE, 600, CAST(DATEADD(DAY, -8, CAST(GETDATE() AS DATE)) AS DATETIME2)),
           N'Recruiter call', N'Priya Nair',
           N'30 minutes. Confirmed remote, salary band, and next steps.'
    FROM dbo.JobApplications WHERE Company = N'Bluebird Logistics';

    INSERT INTO dbo.InterviewEvents
        (JobApplicationId, InterviewDate, InterviewType, Interviewer, Notes)
    SELECT Id, DATEADD(MINUTE, 810, CAST(DATEADD(DAY, 4, CAST(GETDATE() AS DATE)) AS DATETIME2)),
           N'Video', N'Dana Whitfield, hiring manager',
           N'Prepare: project rescue story, Entra roles, CI/CD pipeline walkthrough.'
    FROM dbo.JobApplications WHERE Company = N'Bluebird Logistics';

    INSERT INTO dbo.InterviewEvents
        (JobApplicationId, InterviewDate, InterviewType, Interviewer, Notes)
    SELECT Id, DATEADD(MINUTE, 570, CAST(DATEADD(DAY, -14, CAST(GETDATE() AS DATE)) AS DATETIME2)),
           N'Phone screen', N'Sarah Lindqvist',
           N'Went well. They asked about SQL logins and least privilege.'
    FROM dbo.JobApplications WHERE Company = N'Everline Financial';

    INSERT INTO dbo.InterviewEvents
        (JobApplicationId, InterviewDate, InterviewType, Interviewer, Notes)
    SELECT Id, DATEADD(MINUTE, 660, CAST(DATEADD(DAY, 7, CAST(GETDATE() AS DATE)) AS DATETIME2)),
           N'Panel', N'Engineering panel (3 people)',
           N'Bring questions about their deployment process and code reviews.'
    FROM dbo.JobApplications WHERE Company = N'Everline Financial';

    PRINT 'Seeded 4 fictional interviews.';
END
ELSE
    PRINT 'InterviewEvents table already has rows; seed skipped.';
GO

SELECT a.Id, a.Company, a.RoleTitle, a.Status, a.AppliedDate,
       COUNT(i.Id) AS Interviews
FROM dbo.JobApplications a
LEFT JOIN dbo.InterviewEvents i ON i.JobApplicationId = a.Id
GROUP BY a.Id, a.Company, a.RoleTitle, a.Status, a.AppliedDate
ORDER BY a.AppliedDate DESC;
GO

PRINT 'Step 3 done. The database is ready.';
GO
