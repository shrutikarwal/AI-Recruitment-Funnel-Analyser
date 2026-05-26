using System.ComponentModel.DataAnnotations;
using FunnelAnalyser.Enums;

namespace FunnelAnalyser.DTOs.Candidate
{
    public class CandidateCreateDTO
    {
    public string FullName { get; set; }    = string.Empty;

    [EmailAddress]
    public string Email { get; set; }   = string.Empty;
    public double TenthMarks { get; set; }
    public double TwelfthMarks { get; set; }
    public double CGPA { get; set; }

    public int ExperienceYears { get; set; }
    //public string Skills { get; set; }  = string.Empty;

    //  IMPORTANT
    public CandidateStatus Status { get; set; } 
    // DropOffType is only relevant if Status is DropOff
    // ExitedAt is relevant for both Hired and DropOff to track when the candidate's journey ended
    public int JobId { get; set; }
    
    }
}