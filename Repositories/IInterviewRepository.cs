using JobTracker.Models;

namespace JobTracker.Repositories;

/// <summary>
/// Data-access contract for interviews (child records of an application).
/// </summary>
public interface IInterviewRepository
{
    Task<InterviewEvent?> GetByIdAsync(int id, bool includeApplication = false);
    Task AddAsync(InterviewEvent interview);
    Task UpdateAsync(InterviewEvent interview);
    Task DeleteAsync(InterviewEvent interview);

    /// <summary>Upcoming interviews (today or later), soonest first,
    /// with their parent application loaded for display.</summary>
    Task<List<InterviewEvent>> GetUpcomingAsync(int count);
}
