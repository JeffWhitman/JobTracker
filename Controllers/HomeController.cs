using System.Diagnostics;
using JobTracker.Models;
using JobTracker.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobTracker.Controllers;

public class HomeController : Controller
{
    private readonly IJobApplicationService _applicationService;
    private readonly IInterviewService _interviewService;

    public HomeController(
        IJobApplicationService applicationService,
        IInterviewService interviewService)
    {
        _applicationService = applicationService;
        _interviewService = interviewService;
    }

    public async Task<IActionResult> Index()
    {
        ApplicationStats? stats = null;
        List<JobApplication> recent = new();
        List<InterviewEvent> upcomingInterviews = new();
        List<JobApplication> followUpsDue = new();
        string? dbError = null;

        try
        {
            stats = await _applicationService.GetStatsAsync();
            recent = await _applicationService.GetRecentAsync(5);
            upcomingInterviews = await _interviewService.GetUpcomingAsync(5);

            // Follow-ups due within the next 7 days, overdue included.
            var horizon = DateTime.Today.AddDays(7);
            followUpsDue = (await _applicationService.GetFollowUpsAsync())
                .Where(a => a.NextFollowUpDate!.Value.Date <= horizon)
                .Take(5)
                .ToList();
        }
        catch (Exception ex)
        {
            // Friendly landing page even before the database is set up.
            dbError = ex.Message;
        }

        ViewBag.Stats = stats;
        ViewBag.Recent = recent;
        ViewBag.UpcomingInterviews = upcomingInterviews;
        ViewBag.FollowUpsDue = followUpsDue;
        ViewBag.DbError = dbError;
        return View();
    }

    /// <summary>
    /// Friendly page for a signed-in user who lacks the role a page needs
    /// (wired up as the cookie AccessDeniedPath in Program.cs).
    /// AllowAnonymous so it can never redirect-loop.
    /// </summary>
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
