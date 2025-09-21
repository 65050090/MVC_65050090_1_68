using JobFair.Data;
using JobFair.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobFair.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;
        public AdminController(AppDbContext db) { _db = db; }

        private bool IsAdmin() => HttpContext.Session.GetString("Role") == "Admin";

        public IActionResult Dashboard()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Grades()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var list = await _db.Candidates.OrderBy(c => c.CandidateId).ToListAsync();
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveGrade(string candidateId, string grade)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var c = await _db.Candidates.FirstOrDefaultAsync(x => x.CandidateId == candidateId);
            if (c != null)
            {
                c.Grade = grade;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Grades");
        }
    }
}
