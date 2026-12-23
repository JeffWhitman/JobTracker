# Job Tracker

A small, colorful ASP.NET Core MVC app for tracking job applications:
companies, roles, salary ranges, statuses, interviews, and follow-up
reminders. Built as Jeff's second practice build — same bones as
Church Membership, different app — to practice the whole
"I have written the program. Now what?" sequence: database security,
Entra ID sign-in with roles, secrets hygiene, GitHub, IIS, and CI/CD.

**Stack:** ASP.NET Core MVC (.NET 10), EF Core, SQL Server,
repository + service layers, Bootstrap + jQuery, floating labels,
Microsoft Entra ID (Microsoft.Identity.Web) with App Roles.

**Ports (chosen so both apps can live side by side):**

| Where | Address |
|---|---|
| Visual Studio (dev) | https://localhost:7252 (http://localhost:5152) |
| Local IIS | http://localhost:8081 |
| Church Membership, for comparison | dev 7251, IIS 8080 |

**Names:** database `JobTrackerDb`, SQL login `jobtracker_app_login`,
database user `jobtracker_app_user`, role `JobTrackerAppRole`,
IIS site/app pool `JobTracker`, physical path `C:\inetpub\JobTracker`.

Seed data is **fictional** — invented companies, people, and postings.
Replace it with real entries once the app is running.

---

## How to run it

### Step 1 — Create the database (one time, in SSMS)

Run the three scripts in `sql/` **in order**, connected as yourself
(Windows authentication). Each is idempotent (safe to re-run) and
prints what it did:

1. `01_CreateDatabaseAndTables.sql` — `JobTrackerDb`, tables
   `dbo.JobApplications` and `dbo.InterviewEvents` (child table,
   cascade delete), check constraints, indexes.
2. `02_CreateLoginUserRole.sql` — **edit the placeholder password
   first**, to a strong password of your own (a different one from
   Church Membership). Creates login → user → role with
   SELECT/INSERT/UPDATE/DELETE on the two tables only.
3. `03_SeedData.sql` — 8 fictional applications, 4 fictional
   interviews, dates relative to today.

### Step 2 — Put the real values in User Secrets (one time)

The committed `appsettings.json` holds **placeholders only**. Real
values live in User Secrets, outside the project folder:

1. In Visual Studio, right-click the **JobTracker** project →
   **Manage User Secrets**.
2. Paste this shape and fill in your real password (Entra IDs come
   in the next section; placeholders are fine until then):

```json
{
  "ConnectionStrings": {
    "JobTrackerDb": "Server=localhost;Database=JobTrackerDb;User Id=jobtracker_app_login;Password=YOUR-REAL-PASSWORD;Encrypt=True;TrustServerCertificate=True"
  },
  "AzureAd": {
    "TenantId": "[YOUR-TENANT-ID]",
    "ClientId": "[YOUR-CLIENT-ID]"
  }
}
```

User Secrets override `appsettings.json` automatically in
Development. They are never committed and never deployed.

### Step 3 — Open and run

Open `JobTracker.slnx` in Visual Studio and press **F5**
(https profile). With Entra placeholders still in place, the app runs
in **local dev mode**: a yellow banner, pretend Admin, every screen
testable. Dashboard, Applications, Follow-ups, Add/Edit/Delete,
interviews on each application's Details page.

---

## Concept 1: the SQL login, user, role, and permissions

Same least-privilege pattern as Church Membership:

- **Login** (`jobtracker_app_login`) — server level, gets into the
  SQL Server building. The connection string uses this SQL login,
  **not** Windows authentication.
- **User** (`jobtracker_app_user`) — database level, gets into the
  `JobTrackerDb` office only.
- **Role** (`JobTrackerAppRole`) — the permission bundle:
  SELECT/INSERT/UPDATE/DELETE on `dbo.JobApplications` and
  `dbo.InterviewEvents`, nothing else. No `db_owner`.
- Mixed-mode authentication must be enabled on the server (already
  done for Church Membership). "Login failed for user
  'jobtracker_app_login'" → check password match first, then
  SSMS → server Properties → Security → mixed mode, restart service.
- Forgot the password? `ALTER LOGIN jobtracker_app_login WITH
  PASSWORD = '...';` then update User Secrets (and
  `appsettings.Production.json` on IIS) to match.

## Concept 2: Microsoft Entra ID sign-in and App Roles

While `TenantId`/`ClientId` are placeholders, dev mode. Once real
GUIDs are in User Secrets, Entra sign-in turns on, **viewing requires
sign-in**, and App Roles decide permissions:

| Role | Can do |
|---|---|
| **Viewer** | Read-only. Buttons for add/edit/delete are hidden. |
| **Editor** | Add and edit applications and interviews. No delete. |
| **Admin** | Everything, including delete. |

Direct URLs to pages your role cannot use land on a friendly
Access Denied page.

### Register the app in your Azure tenant (one time, about 5 minutes)

This is a **new, separate** app registration from Church Membership —
one app, one registration, its own roles and redirect URIs.

1. Azure portal → **Microsoft Entra ID** → **App registrations** →
   **New registration**.
2. Name: `Job Tracker`. Supported account types: **Accounts in this
   organizational directory only** (single tenant — your tenant).
3. Redirect URI: platform **Web**,
   `https://localhost:7252/signin-oidc`. Register.
4. On the Overview page, copy **Application (client) ID** and
   **Directory (tenant) ID** into User Secrets (Step 2 above).
   These are identifiers, not secrets — but keep the committed
   `appsettings.json` on placeholders anyway.
5. **Authentication** → add the remaining Web redirect URIs:
   - `https://localhost:7252/signout-callback-oidc`
   - `http://localhost:8081/signin-oidc` (IIS)
   - `http://localhost:8081/signout-callback-oidc` (IIS)
   
   (The ID tokens checkbox lives under the Authentication
   **Settings** tab in the current portal layout, if you go looking.)
6. No client secret is needed. This app uses the authorization code
   flow without one, same as Church Membership.

**AADSTS50011** ("redirect URI mismatch") means the address the app
sent is not in that list — compare character for character, port
included. That error is good news: the app, IIS, and config all work;
only the list needs the missing line.

### Create the three App Roles and assign yourself Admin (one time)

1. App registration → **App roles** → **Create app role**, three times:
   - Display name `Admin`, Allowed member types **Users/Groups**,
     Value `Admin`, enabled.
   - Same for `Editor` and `Viewer`. Values must match
     `Security/AppRoles.cs` exactly.
2. Assignment happens in **Enterprise applications**, not App
   registrations. Shortcut: the **"Managed application in local
   directory"** link on the App registration Overview page.
3. Enterprise app → **Users and groups** → **Add user/group** → pick
   yourself → pick **Admin** → Assign. If a **Default Access**
   assignment already exists for you, remove/replace it with Admin
   (that was the Church Membership trap).
4. F5. Sign in, Admin badge in the top bar, all buttons visible.

Adding another person later: Entra ID → Users → **Invite external
user**, then assign their role the same way. They only need the app
URL — once it points somewhere reachable (localhost is this PC only;
same-network binding or Azure hosting are the next steps up).

---

## The domain, briefly

- **Dashboard** — counts by status (Applied / Interviewing / Offer /
  Rejected / Closed), upcoming interviews, follow-ups due within
  7 days (overdue included), recent applications.
- **Applications** — searchable/filterable list, full CRUD. Salary
  range is validated (from ≤ to). Posting URL, contact, notes,
  next follow-up date.
- **Details** — everything about one application, plus its
  **interviews** (date/time, type, interviewer, notes) with their
  own add/edit/delete. Deleting an application deletes its
  interviews (cascade).
- **Follow-ups** — live applications with a follow-up date, soonest
  first, red "Due now" badge when today or overdue. Rejected/Closed
  applications drop off automatically.

Layers, same as Church Membership:
Controllers → Services (business rules) → Repositories (data access)
→ EF Core DbContext. Controllers never touch the DbContext.

## Project layout

```
Controllers/    Home (dashboard), Applications, Interviews
Data/           JobTrackerDbContext (EF model, cascade delete)
Models/         JobApplication, InterviewEvent, status/mode/type lists
Repositories/   data access behind interfaces
Services/       business rules behind interfaces
Security/       AppRoles, DevModeAuthenticationHandler
Views/          Razor views, floating-label forms, role-hidden buttons
wwwroot/        blue/teal theme CSS, logo SVG, Bootstrap/jQuery libs
sql/            01 tables, 02 login/user/role, 03 fictional seed
deploy/         Deploy-ToIis.ps1 (used by CI/CD and by hand)
.github/        workflows/deploy-local-iis.yml (ready-made)
DRIVER-CHECKLIST.md   Jeff drives: the full setup sequence
```

## Putting this on GitHub safely

- `.gitignore` is ready-made: `bin/`, `obj/`, `.vs/`,
  `publish-staging/`, and `appsettings.Development.json` /
  `appsettings.Local.json` / `appsettings.Production.json` never
  get committed.
- Committed `appsettings.json` = placeholders only. Before the first
  push, eyeball Git Changes / `git status` and confirm no real
  password or Entra IDs are in any file. (TenantId/ClientId are
  identifiers, not secrets, but placeholders in the repo is the
  clean habit.)
- Real values: User Secrets (dev), `appsettings.Production.json`
  inside `C:\inetpub\JobTracker` only (IIS). The deploy script
  preserves that file across every deploy.

## CI/CD: deploy to local IIS on every push

`.github/workflows/deploy-local-iis.yml` is ready-made, mirroring the
Church Membership pipeline that already works:

- Triggers on push to `main` (+ manual run from the Actions tab).
- Runs on a **self-hosted Windows runner** on Jeff's PC (GitHub's
  cloud runners cannot reach localhost IIS). This repo needs its
  **own** runner registration and folder — see DRIVER-CHECKLIST.md.
- Restore → Release build (broken build never touches the site) →
  vulnerability check, visible but non-blocking
  (`dotnet list package --vulnerable --include-transitive`) →
  publish to staging → `deploy/Deploy-ToIis.ps1` (stop pool,
  robocopy mirror preserving `appsettings.Production.json`,
  start pool) → health check with **curl.exe**, passing on
  **200 or 302** (302 = redirect to Entra sign-in = app is up;
  Windows PowerShell's Invoke-WebRequest hides that response —
  learned the hard way, Dec 19, 2026).

Full sequence, traps included: **DRIVER-CHECKLIST.md**.

## Package versions

Latest compatible patch releases, transitive included (standing
lesson — no NuGet security warnings): EF Core **10.0.16**,
Microsoft.Identity.Web / .UI **4.19.0**, plus a direct
Microsoft.Bcl.Cryptography **10.0.16** reference overriding the
vulnerable transitive 10.0.2 (GHSA-jhxf-6qff-p2jg).
