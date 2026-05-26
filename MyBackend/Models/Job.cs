using System.ComponentModel.DataAnnotations;
using FunnelAnalyser.Enums;

namespace FunnelAnalyser.Models
{
    public class Job
    {
    public int JobId { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;    
    public string Description { get; set; }  = string.Empty;   // Full JD
    
    public JobState State { get; set; } = JobState.Active;

    public DateTime PostedDate { get; set; } = DateTime.UtcNow;

    //  RELATIONSHIP- navigational property to access candidates for this job
    public ICollection<Candidate> Candidates { get; set; } = new List<Candidate>();

    public DateTime? Deadline { get; set; } = null;    //till when the job is active
    public DateTime? ClosedDate { get; set; } = null;   // when job was closed  
}
}