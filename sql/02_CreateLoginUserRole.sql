/* ============================================================================
   Job Tracker — Step 2 of 3: SQL Server security
   (login -> user -> role -> least-privilege permissions)
   ----------------------------------------------------------------------------
   Same pattern you built for Church Membership, Jeff:

     LOGIN  = server level. Gets you into the building (the SQL Server).
     USER   = database level. Gets you into one office (JobTrackerDb).
     ROLE   = a named bundle of permissions inside the database.
              Permissions go on the ROLE; the USER joins the role.
     LEAST PRIVILEGE = the app can only SELECT / INSERT / UPDATE / DELETE
              rows in dbo.JobApplications and dbo.InterviewEvents.
              No db_owner ("way too much power"), no other databases.

   BEFORE YOU RUN THIS:
   1. Change the placeholder password below to a strong one of your own.
      (A DIFFERENT password from Church Membership — one app, one login.)
   2. Put the SAME password in User Secrets (development) — never commit
      the real one to GitHub. appsettings.json keeps the placeholder.
   3. SQL logins need mixed-mode authentication, which you already enabled
      for Church Membership. If the app says "Login failed for user
      'jobtracker_app_login'", check the password first, then:
      SSMS -> right-click server -> Properties -> Security ->
      "SQL Server and Windows Authentication mode", restart the service.

   Safe to re-run. (Re-running does NOT change the password; use
   ALTER LOGIN ... WITH PASSWORD = '...' if you ever forget it, then
   update User Secrets / appsettings.Production.json to match.)
   ============================================================================ */

USE master;
GO

/* ----------------------------------------------------------------------------
   1) LOGIN (server level)
   ---------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'jobtracker_app_login')
BEGIN
    CREATE LOGIN jobtracker_app_login
        WITH PASSWORD = N'ChangeMe!StrongPassword123',   -- <<< CHANGE THIS PASSWORD
             CHECK_POLICY = ON,        -- enforce Windows password policy
             CHECK_EXPIRATION = OFF;   -- app account: do not expire under the app
    PRINT 'Login jobtracker_app_login created.';
END
ELSE
    PRINT 'Login jobtracker_app_login already exists. (Password NOT changed by re-running.)';
GO

USE JobTrackerDb;
GO

/* ----------------------------------------------------------------------------
   2) USER (database level), linked to the login above
   ---------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'jobtracker_app_user')
BEGIN
    CREATE USER jobtracker_app_user FOR LOGIN jobtracker_app_login;
    PRINT 'User jobtracker_app_user created in JobTrackerDb.';
END
ELSE
    PRINT 'User jobtracker_app_user already exists.';
GO

/* ----------------------------------------------------------------------------
   3) CUSTOM ROLE (database level) — our own bundle of permissions,
      covering only this app's two tables (least privilege done properly,
      instead of db_datareader/db_datawriter which cover every table).
   ---------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.database_principals
               WHERE name = N'JobTrackerAppRole' AND type = 'R')
BEGIN
    CREATE ROLE JobTrackerAppRole;
    PRINT 'Role JobTrackerAppRole created.';
END
ELSE
    PRINT 'Role JobTrackerAppRole already exists.';
GO

/* ----------------------------------------------------------------------------
   4) GRANT least-privilege permissions TO THE ROLE (not to the user).
   ---------------------------------------------------------------------------- */
GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.JobApplications TO JobTrackerAppRole;
GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.InterviewEvents TO JobTrackerAppRole;
PRINT 'Granted SELECT/INSERT/UPDATE/DELETE on both tables to JobTrackerAppRole.';
GO

/* ----------------------------------------------------------------------------
   5) Put the USER in the ROLE. The user inherits the role's permissions.
   ---------------------------------------------------------------------------- */
IF IS_ROLEMEMBER(N'JobTrackerAppRole', N'jobtracker_app_user') = 0
BEGIN
    ALTER ROLE JobTrackerAppRole ADD MEMBER jobtracker_app_user;
    PRINT 'jobtracker_app_user added to JobTrackerAppRole.';
END
ELSE
    PRINT 'jobtracker_app_user is already in JobTrackerAppRole.';
GO

/* ----------------------------------------------------------------------------
   Quick self-check: what can this user actually do in this database?
   ---------------------------------------------------------------------------- */
EXECUTE AS USER = N'jobtracker_app_user';
SELECT * FROM fn_my_permissions(N'dbo.JobApplications', N'OBJECT');
SELECT * FROM fn_my_permissions(N'dbo.InterviewEvents', N'OBJECT');
REVERT;
GO

PRINT 'Step 2 done. Next run 03_SeedData.sql';
GO
