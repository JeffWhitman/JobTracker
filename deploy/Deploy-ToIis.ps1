<#
.SYNOPSIS
    Deploys a published Job Tracker build into the local IIS site.

.DESCRIPTION
    Called by .github/workflows/deploy-local-iis.yml on every push to main,
    but you can also run it by hand in an elevated PowerShell window:

        .\deploy\Deploy-ToIis.ps1

    What it does, in order:
      1. Checks the publish folder and IIS folder exist.
      2. Stops the IIS app pool (so no files are locked while copying).
         If the pool is already stopped, that is fine, not an error.
      3. Mirrors the publish output into the IIS physical path with robocopy,
         PRESERVING the one thing that must never be overwritten or deleted:
           - appsettings.Production.json  (real secrets; exists ONLY on
             this machine, never in GitHub)
      4. Starts the app pool again.
      5. Reports success. (The workflow's health check then proves the
         site actually answers.)

    The script is idempotent: running it twice in a row is safe and lands
    in the same state.

    Exit codes: 0 = success. Non-zero = something failed; read the message.
    Robocopy has its own exit codes where 0-7 all mean success -- handled
    below so a good copy never looks like a failure.
#>

param(
    [string]$SiteName     = "JobTracker",
    [string]$AppPoolName  = "JobTracker",
    [string]$PhysicalPath = "C:\inetpub\JobTracker",
    [string]$PublishPath  = "$PSScriptRoot\..\publish-staging"
)

# Stop on the first real error instead of plowing ahead half-deployed.
$ErrorActionPreference = "Stop"

$appcmd = "$env:SystemRoot\System32\inetsrv\appcmd.exe"

Write-Host "=== Deploying $SiteName ==="
Write-Host "From (publish): $PublishPath"
Write-Host "To   (IIS):     $PhysicalPath"
Write-Host "App pool:       $AppPoolName"

# ---------------------------------------------------------------------------
# 1. Sanity checks. Fail early with a plain message, before touching IIS.
# ---------------------------------------------------------------------------
if (-not (Test-Path $appcmd)) {
    throw "appcmd.exe not found at $appcmd. Is IIS installed? See DRIVER-CHECKLIST.md (IIS stage)."
}
if (-not (Test-Path $PublishPath)) {
    throw "Publish folder not found: $PublishPath. Run 'dotnet publish' first (the workflow does this for you)."
}
if (-not (Test-Path (Join-Path $PublishPath "JobTracker.dll"))) {
    throw "JobTracker.dll not in $PublishPath. That folder does not look like a publish output."
}
if (-not (Test-Path $PhysicalPath)) {
    Write-Host "IIS physical path does not exist yet; creating $PhysicalPath"
    New-Item -ItemType Directory -Path $PhysicalPath -Force | Out-Null
}

# ---------------------------------------------------------------------------
# 2. Stop the app pool so IIS releases its lock on the DLLs we are replacing.
#    appcmd returns an error if the pool is already stopped; that state is
#    exactly what we want, so we check state first instead of failing.
# ---------------------------------------------------------------------------
$poolState = & $appcmd list apppool $AppPoolName /text:state
if (-not $poolState) {
    throw "App pool '$AppPoolName' not found. Create the IIS site/app pool first (DRIVER-CHECKLIST.md, IIS stage)."
}
if ($poolState -eq "Started") {
    Write-Host "Stopping app pool $AppPoolName ..."
    & $appcmd stop apppool $AppPoolName | Out-Null
    # Give the worker process a moment to actually exit and release files.
    Start-Sleep -Seconds 2
} else {
    Write-Host "App pool $AppPoolName is already stopped. Good."
}

# ---------------------------------------------------------------------------
# 3. Mirror publish output into the IIS folder.
#
#    /MIR   mirror: copy new/changed files AND delete files in the target
#           that no longer exist in the source (keeps the site clean).
#    /XF    exclude FILES: appsettings.Production.json is never copied over
#           or deleted -- it holds the real connection string and Entra IDs
#           and exists only on this machine.
#    /R:3 /W:2  retry a locked file 3 times, wait 2 seconds between tries.
#    /NFL /NDL  quieter log (no per-file/per-directory listing).
#
#    Robocopy exit codes: 0 = nothing to copy, 1 = files copied,
#    2 = extra files deleted, 3 = copied + deleted... 0 through 7 are ALL
#    success. 8 or higher is a real failure. PowerShell would otherwise
#    treat any non-zero code as an error, so we check the range ourselves.
# ---------------------------------------------------------------------------
Write-Host "Copying files (preserving appsettings.Production.json) ..."
robocopy $PublishPath $PhysicalPath /MIR `
    /XF appsettings.Production.json `
    /R:3 /W:2 /NFL /NDL /NJH /NJS
$robocopyCode = $LASTEXITCODE
if ($robocopyCode -ge 8) {
    throw "Robocopy failed with exit code $robocopyCode (8+ means real failure). Files may be locked; check nothing else is using $PhysicalPath."
}
Write-Host "Copy finished (robocopy code $robocopyCode, which is in the success range 0-7)."

# ---------------------------------------------------------------------------
# 4. Start the app pool again. The first request after this compiles/warms
#    up the app, which is why the workflow health check retries for ~30s.
# ---------------------------------------------------------------------------
$poolState = & $appcmd list apppool $AppPoolName /text:state
if ($poolState -ne "Started") {
    Write-Host "Starting app pool $AppPoolName ..."
    & $appcmd start apppool $AppPoolName | Out-Null
}
Write-Host "App pool $AppPoolName is running."

Write-Host "=== Deploy complete. Site should answer at http://localhost:8081 ==="
exit 0
