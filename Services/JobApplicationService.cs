using JobTracker.Models;
using JobTracker.Repositories;

namespace JobTracker.Services;

public class JobApplicationService : IJobApplicationService
{
    private readonly IJobApplicationRepository _repository;

    public JobApplicationService(IJobApplicationRepository repository)
    {
        _repository = repository;
    }

    public Task<List<JobApplication>> GetApplicationsAsync(
        string? search = null, string? status = null) =>
        _repository.GetAllAsync(search, status);

    public Task<JobApplication?> GetApplicationAsync(
        int id, bool includeInterviews = false) =>
        _repository.GetByIdAsync(id, includeInterviews);

    public async Task CreateApplicationAsync(JobApplication application)
    {
        Normalize(application);
        await _repository.AddAsync(application);
    }

    public async Task<bool> UpdateApplicationAsync(JobApplication application)
    {
        var existing = await _repository.GetByIdAsync(application.Id);
        if (existing is null)
        {
            return false;
        }

        Normalize(application);

        // Copy fields onto the tracked entity. (Updating the posted object
        // directly could wipe the Interviews collection; this way the
        // child records are never touched by an application edit.)
        existing.Company = application.Company;
        existing.RoleTitle = application.RoleTitle;
        existing.Location = application.Location;
        existing.WorkMode = application.WorkMode;
        existing.SalaryMin = application.SalaryMin;
        existing.SalaryMax = application.SalaryMax;
        existing.Status = application.Status;
        existing.AppliedDate = application.AppliedDate;
        existing.PostingUrl = application.PostingUrl;
        existing.ContactName = application.ContactName;
        existing.ContactEmail = application.ContactEmail;
        existing.NextFollowUpDate = application.NextFollowUpDate;
        existing.Notes = application.Notes;

        await _repository.UpdateAsync(existing);
        return true;
    }

    public async Task<bool> DeleteApplicationAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            return false;
        }

        // Interviews go with it (cascade delete).
        await _repository.DeleteAsync(existing);
        return true;
    }

    public async Task<ApplicationStats> GetStatsAsync()
    {
        var total = await _repository.CountAsync();
        var applied = await _repository.CountByStatusAsync(ApplicationStatuses.Applied);
        var interviewing = await _repository.CountByStatusAsync(ApplicationStatuses.Interviewing);
        var offer = await _repository.CountByStatusAsync(ApplicationStatuses.Offer);
        var rejected = await _repository.CountByStatusAsync(ApplicationStatuses.Rejected);
        var closed = await _repository.CountByStatusAsync(ApplicationStatuses.Closed);
        return new ApplicationStats(total, applied, interviewing, offer, rejected, closed);
    }

    public Task<List<JobApplication>> GetRecentAsync(int count) =>
        _repository.GetRecentAsync(count);

    public Task<List<JobApplication>> GetFollowUpsAsync() =>
        _repository.GetFollowUpsAsync();

    /// <summary>Small business rules: trim text, blank becomes null, and
    /// never save a status or work mode we do not recognize.</summary>
    private static void Normalize(JobApplication application)
    {
        application.Company = application.Company.Trim();
        application.RoleTitle = application.RoleTitle.Trim();
        application.Location = NullIfBlank(application.Location);
        application.PostingUrl = NullIfBlank(application.PostingUrl);
        application.ContactName = NullIfBlank(application.ContactName);
        application.ContactEmail = NullIfBlank(application.ContactEmail);
        application.Notes = NullIfBlank(application.Notes);

        if (!ApplicationStatuses.All.Contains(application.Status))
        {
            application.Status = ApplicationStatuses.Applied;
        }

        if (!WorkModes.All.Contains(application.WorkMode))
        {
            application.WorkMode = WorkModes.Remote;
        }
    }

    private static string? NullIfBlank(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
