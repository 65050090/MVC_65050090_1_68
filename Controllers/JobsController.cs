using JobFair.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobFair.Controllers
{
    public class JobsController : Controller
    {
        private readonly AppDbContext _db;
        public JobsController(AppDbContext db) => _db = db;

        // หน้าตำแหน่งงานที่เปิด (เรียงตาม Deadline)
        public async Task<IActionResult> Open()
        {
            var jobs = await _db.Jobs
                .Include(j => j.Company)
                .Where(j => j.IsOpen)
                .OrderBy(j => j.Deadline)
                .ToListAsync();
            return View(jobs);
        }

        public async Task<IActionResult> Details(string id)
        {
            if (id == null) return NotFound();
            var job = await _db.Jobs.Include(j => j.Company).FirstOrDefaultAsync(j => j.JobId == id);
            if (job == null) return NotFound();
            return View(job);
        }
    }
}
