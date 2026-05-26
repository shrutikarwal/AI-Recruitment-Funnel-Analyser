//when im putting namespace im gettign error in candidate controller and candidate model
namespace FunnelAnalyser.DTOs.Job


{
public class JobAnalysisDto
{
    public int Applied { get; set; }
    public int Shortlisted { get; set; }
    public int WrittenRound { get; set; }
    public int Interview { get; set; }
    public int HRRound { get; set; }
    public int Selected { get; set; }
}
}