using System.ComponentModel.DataAnnotations;

namespace JobTracker.Models;

/// <summary>
/// One job application being tracked. Maps to dbo.JobApplications,
/// created by sql/01_CreateDatabaseAndTables.sql.
/// </summary>
public class JobApplication
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Company is required.")]
    [StringLength(100)]
    public string Company { get; set; } = string.Empty;

    [Required(ErrorMessage = "Role title is required.")]
    [StringLength(100)]
    [Display(Name = "Role title")]
    public string RoleTitle { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Location { get; set; }

    /// <summary>Remote, Hybrid, or Onsite.</summary>
    [Required]
    [StringLength(20)]
    [Display(Name = "Work mode")]
    public string WorkMode { get; set; } = WorkModes.Remote;

    [Range(0, 10000000, ErrorMessage = "Salary must be zero or more.")]
    [Display(Name = "Salary from ($)")]
    public int? SalaryMin { get; set; }

    [Range(0, 10000000, ErrorMessage = "Salary must be zero or more.")]
    [Display(Name = "Salary to ($)")]
    public int? SalaryMax { get; set; }

    /// <summary>Applied, Interviewing, Offer, Rejected, or Closed.</summary>
    [Required]
    [StringLength(20)]
    public string Status { get; set; } = ApplicationStatuses.Applied;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Applied date")]
    public DateTime AppliedDate { get; set; } = DateTime.Today;

    [Url(ErrorMessage = "That does not look like a valid URL (start with https://).")]
    [StringLength(500)]
    [Display(Name = "Posting URL")]
    public string? PostingUrl { get; set; }

    [StringLength(100)]
    [Display(Name = "Contact name")]
    public string? ContactName { get; set; }

    [EmailAddress(ErrorMessage = "That does not look like a valid email address.")]
    [StringLength(100)]
    [Display(Name = "Contact email")]
    public string? ContactEmail { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Next follow-up")]
    public DateTime? NextFollowUpDate { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    /// <summary>Interviews for this application (child records).</summary>
    public List<InterviewEvent> Interviews { get; set; } = new();

    /// <summary>"$80,000 – $90,000", "$80,000+", "up to $90,000", or "—".</summary>
    public string SalaryRangeLabel => (SalaryMin, SalaryMax) switch
    {
        (int min, int max) => $"${min:N0} – ${max:N0}",
        (int min, null) => $"${min:N0}+",
        (null, int max) => $"up to ${max:N0}",
        _ => "—"
    };

    /// <summary>True when a follow-up is due today or overdue and the
    /// application is still live (not Rejected/Closed).</summary>
    public bool FollowUpDue =>
        NextFollowUpDate.HasValue &&
        NextFollowUpDate.Value.Date <= DateTime.Today &&
        Status != ApplicationStatuses.Rejected &&
        Status != ApplicationStatuses.Closed;
}

public static class ApplicationStatuses
{
    public const string Applied = "Applied";
    public const string Interviewing = "Interviewing";
    public const string Offer = "Offer";
    public const string Rejected = "Rejected";
    public const string Closed = "Closed";

    public static readonly string[] All =
        { Applied, Interviewing, Offer, Rejected, Closed };
}

public static class WorkModes
{
    public const string Remote = "Remote";
    public const string Hybrid = "Hybrid";
    public const string Onsite = "Onsite";

    public static readonly string[] All = { Remote, Hybrid, Onsite };
}
