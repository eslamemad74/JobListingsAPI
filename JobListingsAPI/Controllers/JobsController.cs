using JobListingsAPI.Filters;
using JobListingsAPI.Interfaces;
using JobListingsAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace JobListingsAPI.Controllers
{
    [ApiController]
    [Route("api/jobs")]
    public class JobsController : ControllerBase
    {
        // Controller بيتكلم مع IJobService بس — مش بيعرف AppDbContext خالص
        private readonly IJobService _jobService;

        public JobsController(IJobService jobService)
        {
            _jobService = jobService;
        }

        // GET /api/jobs — بيرجع بس الـ active listings
        [HttpGet]
        public IActionResult GetAll()
        {
            var jobs = _jobService.GetAllActive();
            return Ok(jobs);
        }

        // GET /api/jobs/{id} — بيرجع أي job بالـ ID (حتى لو soft deleted)
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var job = _jobService.GetById(id);
            if (job == null)
                return NotFound($"Job with ID {id} not found.");

            return Ok(job);
        }

        // POST /api/jobs — ValidateJobFilter بيتطبق هنا قبل ما الـ action تشتغل
        [HttpPost]
        [ServiceFilter(typeof(ValidateJobFilter))]
        public IActionResult Create([FromBody] JobListing job)
        {
            _jobService.Create(job);
            return CreatedAtAction(nameof(GetById), new { id = job.Id }, job);
        }

        // PUT /api/jobs/{id} — ValidateJobFilter بيتطبق هنا برضو
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidateJobFilter))]
        public IActionResult Update(int id, [FromBody] JobListing job)
        {
            var existing = _jobService.GetById(id);
            if (existing == null)
                return NotFound($"Job with ID {id} not found.");

            _jobService.Update(id, job);
            return Ok("Job updated successfully.");
        }

        // DELETE /api/jobs/{id} — Soft delete بس، مش بيمسح من DB
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _jobService.GetById(id);
            if (existing == null)
                return NotFound($"Job with ID {id} not found.");

            _jobService.SoftDelete(id);
            return NoContent(); // 204
        }
    }
}