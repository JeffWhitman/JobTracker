using JobTracker.Models;

namespace JobTracker.Services;

/// <summary>
/// Business-logic layer for interviews.
/// </summary>
public interface IInterviewService
{
    Task<InterviewEvent?> GetInterviewAsync(int id, bool includeApplication = false);
    Task CreateInterviewAsync(InterviewEvent interview);
    Task<bool> UpdateInterviewAsync(InterviewEvent interview);
    Task<bool> DeleteInterviewAsync(int id);
    Task<List<InterviewEvent>> GetUpcomingAsync(int count);
}
