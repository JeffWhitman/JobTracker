# Job Tracker: "I have written the program. Now what?" — Driver Checklist

**Jeff drives. Muse verifies each stage before the next.**
Visual Studio for Git, Publish, and User Secrets. SSMS for SQL scripts.
No hours of typing: code, SQL scripts, `.gitignore`, and
`.github/workflows/deploy-local-iis.yml` are ready-made in the zip.

You already did every one of these moves for Church Membership.
This run is repetition until it's muscle memory, with one new piece:
**GitHub Issues**, closed by your commits.

**This app's numbers (different from Church Membership on purpose):**

| Thing | Job Tracker | Church Membership |
|---|---|---|
| Dev (F5) | https://localhost:7252 | https://localhost:7251 |
| IIS | http://localhost:8081 | http://localhost:8080 |
| Database | JobTrackerDb | ChurchMembershipDb |
| SQL login | jobtracker_app_login | church_app_login |
| IIS site / pool / folder | JobTracker / C:\inetpub\JobTracker | ChurchMembership |
| Runner folder | C:\actions-runner-jobtracker | C:\actions-runner |

Check a stage off only when its **Verify** line is true on your screen.
Screenshot anything unfamiliar. One stage at a time.

---

## Stage 0: Unzip and look around

- [ ] Unzip `job-tracker.zip` to `C:\Users\rache\source\repos\job-tracker`
      (same neighborhood as church-membership).
- [ ] Open `JobTracker.slnx` in Visual Studio. Let it restore packages.
- [ ] Peek at the folders: Controllers, Services, Repositories, Models,
      sql, deploy, .github. Same bones, new app.

**Verify:** Solution Explorer shows the JobTracker project, no red
package errors. (NuGet warnings? Screenshot them — there should be none.)

## Stage 1: SQL scripts (SSMS, you run them)

- [ ] Open SSMS, connect with Windows authentication as yourself.
- [ ] Open `sql\01_CreateDatabaseAndTables.sql`, Execute.
- [ ] Open `sql\02_CreateLoginUserRole.sql`. **First** change the
      placeholder password to a strong one of your own — a *different*
      password from Church Membership. One app, one login.
      Keep it handy for Stage 3; do not paste it in chat.
- [ ] Execute script 02. Read the self-check output: your app user can
      SELECT/INSERT/UPDATE/DELETE the two tables, nothing more.
- [ ] Open `sql\03_SeedData.sql`, Execute. Eight fictional applications,
      four fictional interviews. (Made-up companies — your real search
      goes in later, through the app.)

**Verify:** Messages pane shows each "Step N done" line, and the seed
query lists 8 applications with interview counts.

*Trap from last time:* "Login failed for user ..." later almost always
means password mismatch between script 02 and the connection string.
Mixed-mode auth is already enabled from Church Membership.

## Stage 2: Entra registration (you click, Muse checks screenshots)

New, separate registration — Church Membership's stays untouched.

- [ ] Azure portal → Microsoft Entra ID → App registrations →
      **New registration**. Name: `Job Tracker`. Single tenant.
      Redirect URI: platform **Web**,
      `https://localhost:7252/signin-oidc`. Register.
- [ ] Copy **Application (client) ID** and **Directory (tenant) ID**
      from Overview. (Identifiers, not secrets — still, they go in
      User Secrets, not in committed files.)
- [ ] Authentication → add Web redirect URIs:
      `https://localhost:7252/signout-callback-oidc`,
      `http://localhost:8081/signin-oidc`,
      `http://localhost:8081/signout-callback-oidc`.
      *Trap:* type these in the redirect URI boxes, **not** the search
      filter box at the top (that "No results" detour from last time).
      ID tokens checkbox: Authentication **Settings** tab, if needed.
- [ ] App roles → **Create app role** three times: `Admin`, `Editor`,
      `Viewer`. Allowed member types **Users/Groups**, Value exactly
      matching the name, enabled.
- [ ] Overview → **"Managed application in local directory"** link →
      Enterprise application → Users and groups → Add user/group →
      yourself → **Admin** → Assign.
      *Trap:* if a **Default Access** assignment exists for you,
      remove/replace it with Admin.

**Verify:** Users and groups shows you with role Admin.

## Stage 3: User Secrets (Visual Studio)

- [ ] Right-click **JobTracker** project → **Manage User Secrets**.
- [ ] Paste and fill in (your password from Stage 1, IDs from Stage 2):

```json
{
  "ConnectionStrings": {
    "JobTrackerDb": "Server=localhost;Database=JobTrackerDb;User Id=jobtracker_app_login;Password=YOUR-REAL-PASSWORD;Encrypt=True;TrustServerCertificate=True"
  },
  "AzureAd": {
    "TenantId": "YOUR-TENANT-ID",
    "ClientId": "YOUR-CLIENT-ID"
  }
}
```

- [ ] Confirm committed `appsettings.json` still shows placeholders only.

**Verify:** secrets file saved; appsettings.json untouched placeholders.

## Stage 4: F5 proof (nothing goes further until this works)

- [ ] F5 with the **https** profile. Browser opens
      https://localhost:7252.
- [ ] Sign in with Microsoft. Admin badge in the top bar.
- [ ] Dashboard shows status cards, upcoming interviews, follow-ups due.
- [ ] Click an application → Details → its interviews listed.
      Add an interview, edit it. Add an application, edit it.
      (Delete works too — you're Admin. Seed data is fictional.)
- [ ] Sign out (lands on Microsoft's signed-out page), sign back in.

**Verify:** everything above works signed in as Admin.
*Trap:* **AADSTS50011** = a redirect URI is missing/mistyped in
Stage 2. Compare character for character, port 7252 included.
That error proves app + config work; only the list needs fixing.

## Stage 5: Git + GitHub (Visual Studio Git Changes)

- [ ] Git menu → **Create Git Repository** (or Git Changes window →
      Create Git Repository). Local first is fine.
- [ ] Git Changes window: eyeball every file. **No** bin/, obj/, .vs/,
      no appsettings.Development/Production.json, and open
      appsettings.json in the diff — placeholders only, no real
      password, no real Entra IDs. `.gitignore` should already be
      keeping the junk out; your eyes are the second lock.
- [ ] Commit message: `Job Tracker app: applications, interviews, follow-ups, Entra ID roles`
      **Commit All**.
- [ ] Create the GitHub repo: Git Changes / Git Repository window →
      push to a new GitHub repository named `JobTracker`
      (public is fine — placeholders only; private also fine, your call).
      If Visual Studio offers "Create GitHub repository," use it.
      Otherwise create it empty on github.com (no README/.gitignore/
      license checked) and push from Visual Studio.
- [ ] On github.com, open `appsettings.json` in the repo and confirm
      placeholders only. First push will queue a workflow run waiting
      for a runner — expected; Stage 8 fixes that.

**Verify:** repo on GitHub, code visible, placeholders only.

## Stage 6: GitHub Issues (the one new piece)

File the remaining work as issues, then close them with commits.
On github.com → your JobTracker repo → **Issues** → New issue:

- [ ] Issue: `Set up IIS site on port 8081`
- [ ] Issue: `Register second self-hosted runner`
- [ ] Issue: `First green CI/CD deploy`
- [ ] (Optional, yours to invent) Issue: `Replace seed data with real applications`

Closing trick: put `Fixes #1` (real issue number) in a commit message,
push, and GitHub closes that issue automatically, linked to the commit.
That is how real teams tie code to work. The issue, the discussion,
the fix, and the deploy become one trail.

**Verify:** issues listed in the repo, numbers noted.

## Stage 7: IIS site (Administrator Command Prompt + Visual Studio Publish)

IIS and the .NET 10 Hosting Bundle are already installed from Church
Membership. This stage only adds a second site beside the first.

- [ ] Administrator Command Prompt:
      `mkdir C:\inetpub\JobTracker`
- [ ] Create pool + site (No Managed Code, port 8081):

```
%windir%\system32\inetsrv\appcmd add apppool /name:"JobTracker" /managedRuntimeVersion:""
%windir%\system32\inetsrv\appcmd add site /name:"JobTracker" /bindings:http://*:8081 /physicalPath:"C:\inetpub\JobTracker"
%windir%\system32\inetsrv\appcmd set site "JobTracker" /[path='/'].applicationPool:"JobTracker"
```

- [ ] Permissions for the app pool identity:

```
icacls C:\inetpub\JobTracker /grant "IIS AppPool\JobTracker":(OI)(CI)RX
```

- [ ] Production config by hand: Notepad →
      `C:\inetpub\JobTracker\appsettings.Production.json`
      with the real connection string + Entra IDs (same shape as
      User Secrets, plus `"AllowedHosts": "*"` if you like).
      Never screenshot it, never commit it. The deploy script
      preserves it across every deploy.
- [ ] Manual deploy proof, Visual Studio way: right-click project →
      **Publish** → Folder → target `publish-staging` in the project
      folder (or accept the default folder profile) → Publish.
- [ ] Run the deploy script once by hand, elevated PowerShell from
      the project folder: `.\deploy\Deploy-ToIis.ps1`
      (Robocopy code 0–7 = success. It preserves your production config.)
- [ ] Browse http://localhost:8081. Sign in, Admin badge, dashboard.

**Verify:** the IIS copy works by hand before any automation.
*Traps:* AADSTS50011 here means the 8081 redirect URIs from Stage 2
are missing. App pool won't start / 500.19: check the pool is
No Managed Code and the Hosting Bundle is present (`iisreset` as
Administrator after any runtime install).

## Stage 8: Second runner (plain Command Prompt, NOT PowerShell ISE)

Each repo gets its own runner registration. Church Membership's
runner only serves that repo; Job Tracker needs its own.

- [ ] GitHub repo → Settings → Actions → Runners → **New self-hosted
      runner** → Windows, x64. GitHub shows download + configure
      commands with a one-time token (expires in about an hour;
      don't post it anywhere).
- [ ] Open **plain Command Prompt as Administrator** (not PowerShell
      ISE — ISE hides the runner's interactive questions; that was
      the "sitting at Runner Registration" hang last time).
- [ ] `mkdir C:\actions-runner-jobtracker` then `cd` into it.
      (Starting in `C:\WINDOWS\system32` = access denied. `cd C:\`
      first if a command complains.)
- [ ] Run GitHub's download/extract commands, then `config.cmd` with
      the token. Enter through the defaults (labels
      self-hosted/Windows/X64), **N** to run as a service — interactive
      `run.cmd`, same choice as Church Membership.
- [ ] Start it: `run.cmd` in that Administrator window. Leave it open.
      "Listening for Jobs" / "Connected to GitHub" is what you want.
- [ ] Execution policy, if a step fails with "running scripts is
      disabled": `Set-ExecutionPolicy -ExecutionPolicy RemoteSigned
      -Scope CurrentUser`, answer Y, restart the runner elevated.
      (Already set from last time, most likely — this is the reminder.)

**Verify:** runner shows Idle/online in repo Settings → Actions → Runners.

## Stage 9: First green pipeline

- [ ] Small visible change in Visual Studio (a word on the dashboard
      is plenty — you can revert it after, like last time).
- [ ] Git Changes: message like `Dashboard wording tweak. Fixes #3`
      (use your real "First green CI/CD deploy" issue number) →
      dropdown → **Commit All and Push**.
- [ ] GitHub → Actions: watch restore → build → vulnerability check
      (visible, non-blocking) → publish → deploy → health check.
- [ ] Health check passes on **HTTP 302** — that is the redirect to
      Entra sign-in, meaning the app is up and security is on.
      (curl.exe reports it honestly; Invoke-WebRequest hid it last
      time and made a healthy site look dead. Already fixed in the
      workflow — repetition, not re-lecture.)
- [ ] Refresh http://localhost:8081: your change, live.
- [ ] Check the issue: closed automatically by your commit.
- [ ] Optional rep: revert the tweak from Git Repository history,
      push, watch the clean version deploy. You know this move.

**Verify:** green run, live change, issue closed by commit.
Known harmless warning: Node 20 deprecation for actions/checkout@v4
and actions/setup-dotnet@v4, forced to Node 24. Bump someday.

---

## Troubleshooting table (traps already paid for)

| Symptom | Cause | Fix |
|---|---|---|
| Login failed for user 'jobtracker_app_login' | Password mismatch, or mixed mode off | Match script 02 password in User Secrets / production config; SSMS server Properties → Security → mixed mode, restart service |
| AADSTS50011 redirect URI mismatch | URI not registered, or typed in the search box | Add exact URI (port included) under Authentication → Web redirect URIs |
| Access Denied after sign-in | No role, or Default Access instead of Admin | Enterprise applications → Users and groups → assign Admin; sign out/in |
| Edit button "missing" on a wiki/page | GitHub being GitHub | Direct `/_edit` URL, or scroll/zoom; your screenshot is ground truth |
| Runner config hangs, no questions | PowerShell ISE hides prompts | Plain Command Prompt as Administrator |
| mkdir access denied in runner setup | Started in C:\WINDOWS\system32 | `cd C:\` first; use C:\actions-runner-jobtracker |
| "running scripts is disabled" | Execution policy | Set-ExecutionPolicy RemoteSigned -Scope CurrentUser; restart runner elevated |
| Health check HTTP 0, site loads fine | Old Invoke-WebRequest bug | Already fixed: workflow uses curl.exe, passes on 200/302 |
| Workflow queued forever | Runner window closed | Start `run.cmd` elevated; pushes queue safely meanwhile, nothing breaks |
| Real secret in Git Changes | Edited committed appsettings.json | Stop. Move value to User Secrets, restore placeholder, then commit |

## Everyday loop (after setup)

Edit in Visual Studio → Git Changes → commit (mention `Fixes #N`
when closing an issue) → Commit All and Push → Actions green →
refresh http://localhost:8081. Runner window open = deploys happen;
closed = pushes queue. That's the job, done right.
