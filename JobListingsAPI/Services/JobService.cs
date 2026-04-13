using JobListingsAPI.Data;
using JobListingsAPI.Interfaces;
using JobListingsAPI.Models;

namespace JobListingsAPI.Services
{
    public class JobService : IJobService
    {
        private readonly AppDbContext _context;

        public JobService(AppDbContext context)
        {
            _context = context;
        }

        // بترجع بس الـ listings اللي IsActive = true
        public IEnumerable<JobListing> GetAllActive()
        {
            return _context.JobListings.Where(j => j.IsActive).ToList();
        }

        // بترجع أي listing بالـ ID سواء active أو لا (مهم للـ soft delete test)
        public JobListing GetById(int id)
        {
            return _context.JobListings.FirstOrDefault(j => j.Id == id);
        }

        // بتعمل create وبتسيت الـ PostedAt و IsActive أوتوماتيك
        public void Create(JobListing job)
        {
            job.PostedAt = DateTime.Now;
            job.IsActive = true;
            _context.JobListings.Add(job);
            _context.SaveChanges();
        }

        // بتعدل الـ fields الموجودة بس
        public void Update(int id, JobListing job)
        {
            var existing = _context.JobListings.FirstOrDefault(j => j.Id == id);
            if (existing == null) return;

            existing.Title = job.Title;
            existing.Company = job.Company;
            existing.Location = job.Location;
            existing.Salary = job.Salary;

            _context.SaveChanges();
        }

        // Soft delete — بتحط IsActive = false بس، مش بتمسح من DB
        public void SoftDelete(int id)
        {
            var existing = _context.JobListings.FirstOrDefault(j => j.Id == id);
            if (existing == null) return;

            existing.IsActive = false;
            _context.SaveChanges();
        }
    }
}