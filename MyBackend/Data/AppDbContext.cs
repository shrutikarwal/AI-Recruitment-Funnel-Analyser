using Microsoft.EntityFrameworkCore;
using FunnelAnalyser.Models;

namespace FunnelAnalyser.Data
{
    using Microsoft.EntityFrameworkCore;
    using FunnelAnalyser.Models;

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<HrUser> HrUsers { get; set; }
        public DbSet<Job> Jobs { get; set;}
        public DbSet<Candidate> Candidates { get; set; }

        public DbSet<CandidateStageHistory> CandidateStageHistories { get; set; }
    }
}