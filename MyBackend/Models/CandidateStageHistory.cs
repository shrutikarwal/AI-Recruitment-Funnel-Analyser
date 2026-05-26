using FunnelAnalyser.Enums;
using FunnelAnalyser.Models;

namespace FunnelAnalyser.Models
{
    public class CandidateStageHistory
    {
        public int Id { get; set; }

        public int CandidateId { get; set; }
        public Candidate? Candidate { get; set; }

        public CandidateStatus FromStatus { get; set; }
        public CandidateStatus ToStatus { get; set; }

        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    }
}