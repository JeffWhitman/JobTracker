using JobTracker.Models;
using JobTracker.Security;
using JobTracker.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobTracker.Controllers;

// Interviews are child records of an application. Same role rules:
// view any role, create/edit Editor+, delete Admin only.
// After every change we land back on the application's Details page.
[Authorize(Roles = AppRoles.All)]
public class InterviewsController : Controller
{
    private readonly IInterviewService _interviewService;
    private readonly IJobApplicationService _applicationService;

    public InterviewsController(
        IInterviewService interviewService,
        IJobApplicationService applicationService)
    {
        _interviewService = interviewService;
        _applicationService = applicationService;
    }

    // GET: /Interviews/Create?applicationId=5
    [Authorize(Roles = AppRoles.Editors)]
    public async Task<IActionResult> Create(int applicationId)
    {
        var application = await _applicationService.GetApplicationAsync(applicationId);
        if (application is null)
        {
            return NotFound();
        }

        ViewBag.Application = application;
        return View(new InterviewEvent
        {
            JobApplicationId = applicationId,
            InterviewDate = DateTime.Today.AddDays(1).AddHours(10)
        });
    }

    // POST: /Interviews/Create
    [HttpPost]
    [Authorize(Roles = AppRoles.Editors)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InterviewEvent interview)
    {
        var application =
            await _applicationService.GetApplicationAsync(interview.JobApplicationId);
        if (application is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Application = application;
            return View(interview);
        }

        await _interviewService.CreateInterviewAsync(interview);
        TempData["Success"] =
            $"{interview.InterviewType} interview with {application.Company} was added.";
        return RedirectToAction("Details", "Applications",
            new { id = interview.JobApplicationId });
    }

    // GET: /Interviews/Edit/5
    [Authorize(Roles = AppRoles.Editors)]
    public async Task<IActionResult> Edit(int id)
    {
        var interview = await _interviewService.GetInterviewAsync(
            id, includeApplication: true);
        if (interview is null)
        {
            return NotFound();
        }

        ViewBag.Application = interview.JobApplication;
        return View(interview);
    }

    // POST: /Interviews/Edit/5
    [HttpPost]
    [Authorize(Roles = AppRoles.Editors)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, InterviewEvent interview)
    {
        if (id != interview.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Application =
                await _applicationService.GetApplicationAsync(interview.JobApplicationId);
            return View(interview);
        }

        var updated = await _interviewService.UpdateInterviewAsync(interview);
        if (!updated)
        {
            return NotFound();
        }

        TempData["Success"] = "Interview was updated.";
        return RedirectToAction("Details", "Applications",
            new { id = interview.JobApplicationId });
    }

    // GET: /Interviews/Delete/5
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var interview = await _interviewService.GetInterviewAsync(
            id, includeApplication: true);
        if (interview is null)
        {
            return NotFound();
        }

        return View(interview);
    }

    // POST: /Interviews/Delete/5
    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = AppRoles.Admin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var interview = await _interviewService.GetInterviewAsync(id);
        if (interview is null)
        {
            return NotFound();
        }

        var applicationId = interview.JobApplicationId;
        await _interviewService.DeleteInterviewAsync(id);
        TempData["Success"] = "Interview was deleted.";
        return RedirectToAction("Details", "Applications",
            new { id = applicationId });
    }
}
