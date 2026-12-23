using JobTracker.Data;
using JobTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Repositories;

public class JobApplicationRepository : IJobApplicationRepository
{
    private readonly JobTrackerDbContext _db;

    public JobApplicationRepository(JobTrackerDbContext db)
    {
        _db = db;
    }

    public async Task<List<JobApplication>> GetAllAsync(
        string? search = null, string? status = null)
    {
        var query = _db.JobApplications.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(a =>
                a.Company.Contains(term) ||
                a.RoleTitle.Contains(term) ||
                (a.Location != null && a.Location.Contains(term)) ||
                (a.ContactName != null && a.ContactName.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(a => a.Status == status);
        }

        return await query
            .OrderByDescending(a => a.AppliedDate)
            .ThenBy(a => a.Company)
            .ToListAsync();
    }

    public async Task<JobApplication?> GetByIdAsync(
        int id, bool includeInterviews = false)
    {
        if (!includeInterviews)
        {
            return await _db.JobApplications.FindAsync(id);
        }

        return await _db.JobApplications
            .Include(a => a.Interviews.OrderBy(i => i.InterviewDate))
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task AddAsync(JobApplication application)
    {
        _db.JobApplications.Add(application);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(JobApplication application)
    {
        _db.JobApplications.Update(application);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(JobApplication application)
    {
        _db.JobApplications.Remove(application);
        await _db.SaveChangesAsync();
    }

    public async Task<int> CountAsync() =>
        await _db.JobApplications.CountAsync();

    public async Task<int> CountByStatusAsync(string status) =>
        await _db.JobApplications.CountAsync(a => a.Status == status);

    public async Task<List<JobApplication>> GetRecentAsync(int count) =>
        await _db.JobApplications
            .AsNoTracking()
            .OrderByDescending(a => a.AppliedDate)
            .ThenBy(a => a.Company)
            .Take(count)
            .ToListAsync();

    public async Task<List<JobApplication>> GetFollowUpsAsync() =>
        await _db.JobApplications
            .AsNoTracking()
            .Where(a => a.NextFollowUpDate != null &&
                        a.Status != ApplicationStatuses.Rejected &&
                        a.Status != ApplicationStatuses.Closed)
            .OrderBy(a => a.NextFollowUpDate)
            .ThenBy(a => a.Company)
            .ToListAsync();
}
