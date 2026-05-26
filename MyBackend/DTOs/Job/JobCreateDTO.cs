using FunnelAnalyser.Enums;
namespace FunnelAnalyser.DTOs.Job
{
    public class JobCreateDTO
    {
        public string Title { get; set; } = string.Empty;
        
        public string Description { get; set; }  = string.Empty;   // Full JD
       

        public DateTime? Deadline { get; set; } = null;       // Optional application deadline

        public JobState State { get; set; }    = JobState.Active;      // Active, Closed
    }
}