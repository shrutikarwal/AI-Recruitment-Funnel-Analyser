using FunnelAnalyser.Enums;
using System.ComponentModel.DataAnnotations;

namespace FunnelAnalyser.Models
{
public class Candidate
{
    public int Id { get; set; }

    public string FullName { get; set; }    = string.Empty;

    [EmailAddress]
    public string Email { get; set; }   = string.Empty;
    public double TenthMarks { get; set; }
    public double TwelfthMarks { get; set; }
    public double CGPA { get; set; }

    public int ExperienceYears { get; set; }
    // public string Skills { get; set; }  = string.Empty;

    //  IMPORTANT
    public CandidateStatus Status { get; set; } 

    //  RELATIONSHIP
    public int JobId { get; set; }
    public Job Job { get; set; } = null!; // Navigation property
    public ICollection<CandidateStageHistory> StageHistories { get; set; } = new List<CandidateStageHistory>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
}