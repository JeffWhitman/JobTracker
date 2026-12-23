using JobTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Data;

public class JobTrackerDbContext : DbContext
{
    public JobTrackerDbContext(DbContextOptions<JobTrackerDbContext> options)
        : base(options)
    {
    }

    public DbSet<JobApplication> JobApplications => Set<JobApplication>();
    public DbSet<InterviewEvent> InterviewEvents => Set<InterviewEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<JobApplication>(entity =>
        {
            entity.ToTable("JobApplications");
            entity.HasKey(a => a.Id);

            entity.Property(a => a.Company).HasMaxLength(100).IsRequired();
            entity.Property(a => a.RoleTitle).HasMaxLength(100).IsRequired();
            entity.Property(a => a.Location).HasMaxLength(100);
            entity.Property(a => a.WorkMode).HasMaxLength(20).IsRequired();
            entity.Property(a => a.Status).HasMaxLength(20).IsRequired();
            entity.Property(a => a.AppliedDate).HasColumnType("date").IsRequired();
            entity.Property(a => a.PostingUrl).HasMaxLength(500);
            entity.Property(a => a.ContactName).HasMaxLength(100);
            entity.Property(a => a.ContactEmail).HasMaxLength(100);
            entity.Property(a => a.NextFollowUpDate).HasColumnType("date");
            entity.Property(a => a.Notes).HasMaxLength(1000);

            entity.Ignore(a => a.SalaryRangeLabel);
            entity.Ignore(a => a.FollowUpDue);
        });

        modelBuilder.Entity<InterviewEvent>(entity =>
        {
            entity.ToTable("InterviewEvents");
            entity.HasKey(i => i.Id);

            entity.Property(i => i.InterviewDate).IsRequired();
            entity.Property(i => i.InterviewType).HasMaxLength(30).IsRequired();
            entity.Property(i => i.Interviewer).HasMaxLength(100);
            entity.Property(i => i.Notes).HasMaxLength(1000);

            // One application -> many interviews. Deleting the application
            // deletes its interviews (matches ON DELETE CASCADE in SQL).
            entity.HasOne(i => i.JobApplication)
                .WithMany(a => a.Interviews)
                .HasForeignKey(i => i.JobApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
