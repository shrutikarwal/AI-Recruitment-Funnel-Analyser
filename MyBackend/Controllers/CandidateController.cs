using Microsoft.EntityFrameworkCore;    
using Microsoft.AspNetCore.Mvc;
using FunnelAnalyser.Data;
using FunnelAnalyser.Models;
using FunnelAnalyser.DTOs.Candidate;
using FunnelAnalyser.Enums;

namespace FunnelAnalyser.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CandidateController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CandidateController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/candidate/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Candidate>> GetCandidate(int id)
        {
            var candidate = await _context.Candidates.FindAsync(id);

            if(candidate == null)
            {
                return NotFound();
            }

            return candidate;
        }

        //get candidate by job id
        //GET: api/candidate/job/{jobId}

        [HttpGet("job/{jobId}")]
        public async Task<ActionResult<IEnumerable<Candidate>>>GetCandidatesByJobId(int jobId)
        {
            var candidates = await _context.Candidates.Where(c => c.JobId == jobId).ToListAsync();

            if(candidates == null || candidates.Count == 0)
            {
                return NotFound("No candidates found for this job");
            }

            return candidates;
        }

        // POST: api/candidate
        /*[HttpPost]
        public async Task<ActionResult<Candidate>> CreateCandidate([FromBody] CandidateCreateDTO candidateDto)
        {
            var candidate = new Candidate
            {
                FullName = candidateDto.FullName,
                Email = candidateDto.Email,
                TenthMarks = candidateDto.TenthMarks,
                TwelfthMarks = candidateDto.TwelfthMarks,
                CGPA = candidateDto.CGPA,
                ExperienceYears = candidateDto.ExperienceYears,
                Skills = candidateDto.Skills,
                Status = candidateDto.Status,
                JobId = candidateDto.JobId
            };

            _context.Candidates.Add(candidate);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCandidate), new { id = candidate.CandidateId }, candidate);
        }
        */

        // update status
        // PUT: api/candidate/{id}/status
        [HttpPut("{id}/status")]    
        public async Task<IActionResult> UpdateCandidateStatus(int id, [FromBody] CandidateStatus status)
        {
            var candidate = await _context.Candidates.FindAsync(id);

            if(candidate == null)
            {
                return NotFound();
            }

            candidate.Status = status; // Update the candidate's status
            await _context.SaveChangesAsync();

            return Ok("status updated successfully");
        }


    }
}