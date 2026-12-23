using JobTracker.Models;

namespace JobTracker.Services;

/// <summary>
/// Business-logic layer. Controllers call the service; the service
/// calls the repository. Rules like trimming and status checks live here.
/// </summary>
public interface IJobApplicationService
{
    Task<List<JobApplication>> GetApplicationsAsync(
        string? search = null, string? status = null);
    Task<JobApplication?> GetApplicationAsync(int id, bool includeInterviews = false);
    Task CreateApplicationAsync(JobApplication application);
    Task<bool> UpdateApplicationAsync(JobApplication application);
    Task<bool> DeleteApplicationAsync(int id);
    Task<ApplicationStats> GetStatsAsync();
    Task<List<JobApplication>> GetRecentAsync(int count);
    Task<List<JobApplication>> GetFollowUpsAsync();
}

public record ApplicationStats(
    int Total, int Applied, int Interviewing, int Offer, int Rejected, int Closed);
