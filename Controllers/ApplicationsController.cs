using JobTracker.Models;
using JobTracker.Security;
using JobTracker.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobTracker.Controllers;

// Viewing requires sign-in and any role (Admin/Editor/Viewer).
// Create/Edit need Editor or Admin; Delete is Admin only.
[Authorize(Roles = AppRoles.All)]
public class ApplicationsController : Controller
{
    private readonly IJobApplicationService _applicationService;

    public ApplicationsController(IJobApplicationService applicationService)
    {
        _applicationService = applicationService;
    }

    // GET: /Applications
    public async Task<IActionResult> Index(string? search, string? status)
    {
        ViewBag.Search = search;
        ViewBag.Status = status;
        var applications = await _applicationService.GetApplicationsAsync(search, status);
        return View(applications);
    }

    // GET: /Applications/FollowUps
    public async Task<IActionResult> FollowUps()
    {
        var followUps = await _applicationService.GetFollowUpsAsync();
        return View(followUps);
    }

    // GET: /Applications/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var application = await _applicationService.GetApplicationAsync(
            id, includeInterviews: true);
        if (application is null)
        {
            return NotFound();
        }

        return View(application);
    }

    // GET: /Applications/Create
    [Authorize(Roles = AppRoles.Editors)]
    public IActionResult Create()
    {
        return View(new JobApplication { AppliedDate = DateTime.Today });
    }

    // POST: /Applications/Create
    [HttpPost]
    [Authorize(Roles = AppRoles.Editors)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(JobApplication application)
    {
        ValidateSalaryRange(application);
        if (!ModelState.IsValid)
        {
            return View(application);
        }

        await _applicationService.CreateApplicationAsync(application);
        TempData["Success"] =
            $"Application to {application.Company} ({application.RoleTitle}) was added.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Applications/Edit/5
    [Authorize(Roles = AppRoles.Editors)]
    public async Task<IActionResult> Edit(int id)
    {
        var application = await _applicationService.GetApplicationAsync(id);
        if (application is null)
        {
            return NotFound();
        }

        return View(application);
    }

    // POST: /Applications/Edit/5
    [HttpPost]
    [Authorize(Roles = AppRoles.Editors)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, JobApplication application)
    {
        if (id != application.Id)
        {
            return NotFound();
        }

        ValidateSalaryRange(application);
        if (!ModelState.IsValid)
        {
            return View(application);
        }

        var updated = await _applicationService.UpdateApplicationAsync(application);
        if (!updated)
        {
            return NotFound();
        }

        TempData["Success"] =
            $"Application to {application.Company} was updated.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Applications/Delete/5
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var application = await _applicationService.GetApplicationAsync(
            id, includeInterviews: true);
        if (application is null)
        {
            return NotFound();
        }

        return View(application);
    }

    // POST: /Applications/Delete/5
    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = AppRoles.Admin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var application = await _applicationService.GetApplicationAsync(id);
        var deleted = await _applicationService.DeleteApplicationAsync(id);

        if (deleted && application is not null)
        {
            TempData["Success"] =
                $"Application to {application.Company} was deleted.";
        }

        return RedirectToAction(nameof(Index));
    }

    private void ValidateSalaryRange(JobApplication application)
    {
        if (application.SalaryMin.HasValue && application.SalaryMax.HasValue &&
            application.SalaryMin.Value > application.SalaryMax.Value)
        {
            ModelState.AddModelError(
                nameof(JobApplication.SalaryMax),
                "Salary to must be the same as or more than salary from.");
        }
    }
}
