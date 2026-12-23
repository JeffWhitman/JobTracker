using JobTracker.Data;
using JobTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Repositories;

public class InterviewRepository : IInterviewRepository
{
    private readonly JobTrackerDbContext _db;

    public InterviewRepository(JobTrackerDbContext db)
    {
        _db = db;
    }

    public async Task<InterviewEvent?> GetByIdAsync(
        int id, bool includeApplication = false)
    {
        if (!includeApplication)
        {
            return await _db.InterviewEvents.FindAsync(id);
        }

        return await _db.InterviewEvents
            .Include(i => i.JobApplication)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task AddAsync(InterviewEvent interview)
    {
        _db.InterviewEvents.Add(interview);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(InterviewEvent interview)
    {
        _db.InterviewEvents.Update(interview);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(InterviewEvent interview)
    {
        _db.InterviewEvents.Remove(interview);
        await _db.SaveChangesAsync();
    }

    public async Task<List<InterviewEvent>> GetUpcomingAsync(int count) =>
        await _db.InterviewEvents
            .AsNoTracking()
            .Include(i => i.JobApplication)
            .Where(i => i.InterviewDate >= DateTime.Today)
            .OrderBy(i => i.InterviewDate)
            .Take(count)
            .ToListAsync();
}
