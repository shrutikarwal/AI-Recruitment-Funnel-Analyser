using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using FunnelAnalyser.DTOs;
using FunnelAnalyser.Services;
using FunnelAnalyser.Models;
using FunnelAnalyser.Data;
using Microsoft.AspNetCore.Authorization;
using FunnelAnalyser.Enums;
using FunnelAnalyser.DTOs.Job;



namespace FunnelAnalyser.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    
    public class JobController : ControllerBase
    {
        private readonly AppDbContext _context;

        public JobController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/job
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Job>>> GetJobs()
        {
            return await _context.Jobs.ToListAsync();
        }

        // GET: api/job/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Job>> GetJob(int id)
        {
            var job = await _context.Jobs.FindAsync(id);

            if (job == null)
            {
                return NotFound();
            }
            return job;
        }

        // POST: api/job
        [HttpPost]
        public async Task<ActionResult<Job>> CreateJob([FromBody] JobCreateDTO jobDto)
        {

            var job = new Job
            {
                Title = jobDto.Title,
                Description = jobDto.Description,
                Deadline = jobDto.Deadline,
                State = jobDto.State
            };
            _context.Jobs.Add(job);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetJobs), new { id = job.JobId }, job);
        }


        // POST: api/job/{id}/close
        [HttpPost("{id}/close")]
        public async Task<IActionResult> CloseJob(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
                return NotFound("Job not found");

            
            job.State = JobState.Closed;
            //job.Deadline = DateTime.UtcNow;
            job.ClosedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return NoContent(); 

        
        }


        // {id}/funnelAnalysis
        [HttpGet("{id}/funnelAnalysis")]
        public async Task<ActionResult<JobAnalysisDto>> GetJobAnalysis(int id)
        {
            //chacking if job exists or not
            var jobExists = await _context.Jobs.AnyAsync(j => j.JobId == id);
            if(!jobExists)
                return NotFound("Job not found");
            
            // get candidates for the job
            var candidates = await _context.Candidates
                .Where(c => c.JobId == id)
                .ToListAsync();

            // prepare analysis
            var analysis = new JobAnalysisDto
        {
            Applied = CountReachedStage(candidates, CandidateStatus.Applied),
            Shortlisted = CountReachedStage(candidates, CandidateStatus.Shortlisted),
            WrittenRound = CountReachedStage(candidates, CandidateStatus.WrittenRound),
            Interview = CountReachedStage(candidates, CandidateStatus.Interview),
            HRRound = CountReachedStage(candidates, CandidateStatus.HRRound),
            Selected = candidates.Count(c => c.Status == CandidateStatus.Selected)
        };
            return Ok(analysis);
        }

        //{id}/dropoutAnalysis
        [HttpGet("{id}/dropoutAnalysis")]
        public async Task<ActionResult<DropoutAnalysisDto>> GetDropoutAnalysis(int id)
        {
            // checking if job exists or not
            var jobExists = await _context.Jobs.AnyAsync(j => j.JobId == id);
            if (!jobExists)
                return NotFound("Job not found");   

            // get candidates for the job
            var candidates = await _context.Candidates
                .Where(c => c.JobId == id)
                .ToListAsync();

            var applied = CountReachedStage(candidates, CandidateStatus.Applied);
            var shortlisted = CountReachedStage(candidates, CandidateStatus.Shortlisted);
            var written = CountReachedStage(candidates, CandidateStatus.WrittenRound);
            var interview = CountReachedStage(candidates, CandidateStatus.Interview);
            var hr = CountReachedStage(candidates, CandidateStatus.HRRound);
            var selected = candidates.Count(c => c.Status == CandidateStatus.Selected);
            var total = candidates.Count(c => c.JobId == id);
            //how much percentage of candidates dropped out at each stage
            var analysis = new DropoutAnalysisDto
            {
                Applied = applied > 0
                    ? ((double)(applied - shortlisted) / applied) * 100
                    : 0,

                Shortlisted = shortlisted > 0
                    ? ((double)(shortlisted - written) / shortlisted) * 100
                    : 0,

                WrittenRound = written > 0
                    ? ((double)(written - interview) / written) * 100
                    : 0,

                Interview = interview > 0
                    ? ((double)(interview - hr) / interview) * 100
                    : 0,

                HRRound = hr > 0
                    ? ((double)(hr - selected) / hr) * 100
                    : 0,

                Selected = total > 0
                    ? ((double)selected / total) * 100
                    : 0
    };

                return Ok(analysis);
        }

        //outcome distribution
        //{id}/outcomeDistribution
        [HttpGet("{id}/outcomeDistribution")]
        public async Task<ActionResult<OutcomeDistributionDto>> GetOutcomeDistribution(int id)
        {
            // checking if job exists or not
            var jobExists = await _context.Jobs.AnyAsync(j => j.JobId == id);
            if (!jobExists)
                return NotFound("Job not found");

            // get candidates for the job
            var candidates = await _context.Candidates
                .Where(c => c.JobId == id)
                .ToListAsync();

            var totalCandidates = candidates.Count;

            var selectedCount = candidates.Count(c => c.Status == CandidateStatus.Selected);
            var dropoutCount = totalCandidates - selectedCount;

            var distribution = new OutcomeDistributionDto
            {
                SelectedPercentage = totalCandidates > 0 ? (double)selectedCount / totalCandidates * 100 : 0,
                DropoutPercentage = totalCandidates > 0 ? (double)dropoutCount / totalCandidates * 100 : 0
            };

            return Ok(distribution);
        }

        // {id}/overview
        [HttpGet("{id}/overview")]
        public async Task<ActionResult<JobOverviewDto>> GetJobOverview(int id)
        {
            // checking if job exists or not
            var jobExists = await _context.Jobs.AnyAsync(j => j.JobId == id);
            if (!jobExists)
                return NotFound("Job not found");

            // get candidates for the job
            var candidates = await _context.Candidates
                .Where(c => c.JobId == id)
                .ToListAsync();

            var totalApplications = candidates.Count;
            var appliedApplications = candidates.Count(c => c.Status >= CandidateStatus.Applied);
            var shortlistedApplications = candidates.Count(c => c.Status >= CandidateStatus.Shortlisted);
            var writtenRoundApplications = candidates.Count(c => c.Status >= CandidateStatus.WrittenRound);
            var interviewApplications = candidates.Count(c => c.Status >= CandidateStatus.Interview);
            var hrRoundApplications = candidates.Count(c => c.Status >= CandidateStatus.HRRound);
            var selectedApplications = candidates.Count(c => c.Status == CandidateStatus.Selected);
            var rejectedApplications = totalApplications - selectedApplications;

            var overview = new JobOverviewDto
            {
                TotalApplications = totalApplications,
                SelectedApplications = selectedApplications,
                RejectedApplications = rejectedApplications,
                ShortlistedApplications = shortlistedApplications,
                WrittenRoundApplications = writtenRoundApplications,
                InterviewApplications = interviewApplications,
                HrRoundApplications = hrRoundApplications
            };

            return Ok(overview);
        }

        private int CountReachedStage(List<Candidate> candidates, CandidateStatus status)
        {
            return candidates.Count(c => c.Status >= status);
        }
        
           

        
    }



}


