using JobFair.Data;
using JobFair.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobFair.Controllers
{
    public class ApplicationsController : Controller
    {
        private readonly AppDbContext _db;
        public ApplicationsController(AppDbContext db) => _db = db;

        // GET: /Applications/Apply/{jobId}
        [HttpGet]
        public async Task<IActionResult> Apply(string jobId)
        {
            var job = await _db.Jobs.FirstOrDefaultAsync(j => j.JobId == jobId && j.IsOpen);
            if (job == null) return NotFound();

            ViewBag.Job = job;
            // แยก model ตามประเภทงาน
            if (job.JobType == JobType.Coop) return View(new CoopApplicationModel { JobId = jobId });
            else return View(new RegularApplicationModel { JobId = jobId });
        }

        // POST: Co-op
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplyCoop(CoopApplicationModel vm)
        {
            var job = await _db.Jobs.FirstOrDefaultAsync(j => j.JobId == vm.JobId);
            if (job == null || !job.IsOpen || job.JobType != JobType.Coop)
                return BadRequest("ตำแหน่งไม่พร้อมสมัคร");

            if (!ModelState.IsValid)
            {
                ViewBag.Job = job;
                return View("Apply", vm);
            }

            // ลงเวลาจากเครื่อง
            var app = new Application
            {
                JobId = vm.JobId,
                CandidateId = vm.CandidateId,
                AppliedAt = DateTime.Now,
                Note = vm.Note
            };
            _db.Applications.Add(app);
            await _db.SaveChangesAsync();

            // Business Rule: สมัครเสร็จ → กลับหน้าตำแหน่งงานเปิด
            return RedirectToAction("Open", "Jobs");
        }

        // POST: Normal
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplyRegular(RegularApplicationModel vm)
        {
            var job = await _db.Jobs.FirstOrDefaultAsync(j => j.JobId == vm.JobId);
            if (job == null || !job.IsOpen || job.JobType != JobType.Normal)
                return BadRequest("ตำแหน่งไม่พร้อมสมัคร");

            if (!ModelState.IsValid)
            {
                ViewBag.Job = job;
                return View("Apply", vm);
            }

            var app = new Application
            {
                JobId = vm.JobId,
                CandidateId = vm.CandidateId,
                AppliedAt = DateTimeOffset.UtcNow,
                Note = vm.Note
            };
            _db.Applications.Add(app);
            await _db.SaveChangesAsync();

            return RedirectToAction("Open", "Jobs");
        }
    }
}
