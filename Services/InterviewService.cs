using JobTracker.Models;
using JobTracker.Repositories;

namespace JobTracker.Services;

public class InterviewService : IInterviewService
{
    private readonly IInterviewRepository _repository;

    public InterviewService(IInterviewRepository repository)
    {
        _repository = repository;
    }

    public Task<InterviewEvent?> GetInterviewAsync(
        int id, bool includeApplication = false) =>
        _repository.GetByIdAsync(id, includeApplication);

    public async Task CreateInterviewAsync(InterviewEvent interview)
    {
        Normalize(interview);
        await _repository.AddAsync(interview);
    }

    public async Task<bool> UpdateInterviewAsync(InterviewEvent interview)
    {
        var existing = await _repository.GetByIdAsync(interview.Id);
        if (existing is null)
        {
            return false;
        }

        Normalize(interview);

        existing.InterviewDate = interview.InterviewDate;
        existing.InterviewType = interview.InterviewType;
        existing.Interviewer = interview.Interviewer;
        existing.Notes = interview.Notes;
        // JobApplicationId never changes: an interview belongs to the
        // application it was created under.

        await _repository.UpdateAsync(existing);
        return true;
    }

    public async Task<bool> DeleteInterviewAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            return false;
        }

        await _repository.DeleteAsync(existing);
        return true;
    }

    public Task<List<InterviewEvent>> GetUpcomingAsync(int count) =>
        _repository.GetUpcomingAsync(count);

    private static void Normalize(InterviewEvent interview)
    {
        interview.Interviewer = NullIfBlank(interview.Interviewer);
        interview.Notes = NullIfBlank(interview.Notes);

        if (!InterviewTypes.All.Contains(interview.InterviewType))
        {
            interview.InterviewType = InterviewTypes.Video;
        }
    }

    private static string? NullIfBlank(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
