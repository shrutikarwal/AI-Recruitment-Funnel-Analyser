using System.ComponentModel.DataAnnotations;
using FunnelAnalyser.Enums;
namespace FunnelAnalyser.Models
{
    public class Job
    {
    public int JobId { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;      // e.g. Software Engineer
    public string Department { get; set; }  = string.Empty;   // e.g. IT, HR, Data Science
    public string Location { get; set; }   = string.Empty;     // e.g. Gurgaon, Remote

    public JobType JobType { get; set; }  = JobType.Unknown;       // Full-time, Intern, Contract
    public string ExperienceLevel { get; set; } = string.Empty; // Fresher, 1-3 yrs, etc.

    public string Description { get; set; }  = string.Empty;   // Full JD
    public string Requirements { get; set; }  = string.Empty;  // Skills / qualifications

    [Range(1, 1000)]
    public int Openings { get; set; }         // number of vacancies

    public DateTime PostedDate { get; set; } = DateTime.UtcNow;
    public DateTime? Deadline { get; set; } = null;       // Optional application deadline

    public JobStatus Status { get; set; }    = JobStatus.Unknown;      // Active, Closed, Draft

    // Navigation Property (important for funnel analysis)
    //public List<Application> Applications { get; set; } = new List<Application>();
}
}