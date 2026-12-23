using JobTracker.Models;

namespace JobTracker.Repositories;

/// <summary>
/// Data-access contract for job applications. The service layer talks to
/// this interface, never to the DbContext directly.
/// </summary>
public interface IJobApplicationRepository
{
    Task<List<JobApplication>> GetAllAsync(string? search = null, string? status = null);
    Task<JobApplication?> GetByIdAsync(int id, bool includeInterviews = false);
    Task AddAsync(JobApplication application);
    Task UpdateAsync(JobApplication application);
    Task DeleteAsync(JobApplication application);
    Task<int> CountAsync();
    Task<int> CountByStatusAsync(string status);
    Task<List<JobApplication>> GetRecentAsync(int count);

    /// <summary>Live applications with a follow-up date, soonest first.
    /// Overdue ones naturally sort to the top.</summary>
    Task<List<JobApplication>> GetFollowUpsAsync();
}
