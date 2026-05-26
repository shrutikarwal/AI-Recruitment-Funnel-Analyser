namespace FunnelAnalyser.DTOs.Job
{
    public class JobOverviewDto
    {
        public int TotalApplications { get; set; }
        public int SelectedApplications { get; set; }
        public int RejectedApplications { get; set; }
        public int ShortlistedApplications { get; set; }
        public int WrittenRoundApplications { get; set; }
        public int InterviewApplications { get; set; }
        public int HrRoundApplications { get; set; }
    }
}
