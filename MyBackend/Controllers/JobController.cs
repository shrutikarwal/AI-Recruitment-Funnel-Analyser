using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using FunnelAnalyser.DTOs;
using FunnelAnalyser.Services;
using FunnelAnalyser.Models;
using FunnelAnalyser.Data;
using Microsoft.AspNetCore.Authorization;

namespace FunnelAnalyser.Controllers
{
    [Authorize]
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

        // POST: api/job
        [HttpPost]
        public async Task<ActionResult<Job>> CreateJob(Job job)
        {
            _context.Jobs.Add(job);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetJobs), new { id = job.JobId }, job);
        }
        
    }




}


