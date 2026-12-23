using System.ComponentModel.DataAnnotations;

namespace JobTracker.Models;

/// <summary>
/// One interview (or recruiter call) for a job application.
/// Maps to dbo.InterviewEvents. Deleting the parent application
/// deletes its interviews (cascade, set in the SQL script and EF model).
/// </summary>
public class InterviewEvent
{
    public int Id { get; set; }

    [Display(Name = "Application")]
    public int JobApplicationId { get; set; }

    public JobApplication? JobApplication { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    [Display(Name = "Date and time")]
    public DateTime InterviewDate { get; set; } = DateTime.Today.AddHours(10);

    /// <summary>Phone screen, Video, On-site, Technical, Panel, Recruiter call.</summary>
    [Required]
    [StringLength(30)]
    [Display(Name = "Interview type")]
    public string InterviewType { get; set; } = InterviewTypes.Video;

    [StringLength(100)]
    public string? Interviewer { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }
}

public static class InterviewTypes
{
    public const string PhoneScreen = "Phone screen";
    public const string Video = "Video";
    public const string OnSite = "On-site";
    public const string Technical = "Technical";
    public const string Panel = "Panel";
    public const string RecruiterCall = "Recruiter call";

    public static readonly string[] All =
        { PhoneScreen, Video, OnSite, Technical, Panel, RecruiterCall };
}
