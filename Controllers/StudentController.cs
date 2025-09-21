using JobFair.Data;
using JobFair.Models;
using Microsoft.AspNetCore.Mvc;

namespace JobFair.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _db;
        public StudentController(AppDbContext db) { _db = db; }

        private bool IsStudent() => HttpContext.Session.GetString("Role") == "Student";

        [HttpGet]
        public IActionResult Register()
        {
            if (!IsStudent()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(string candidateId, string firstName, string lastName, string email)
        {
            if (!IsStudent()) return RedirectToAction("Login", "Account");

            // validate แบบง่าย
            if (string.IsNullOrWhiteSpace(candidateId) ||
                string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(email))
            {
                ModelState.AddModelError("", "กรอกข้อมูลให้ครบ");
                return View();
            }

            // เพิ่มผู้สมัครสถานะกำลังศึกษา
            var c = new Candidate
            {
                CandidateId = candidateId,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Status = CandidateStatus.Studying
            };
            _db.Candidates.Add(c);
            _db.SaveChanges();

            TempData["ok"] = "ลงทะเบียนสำเร็จ";
            return RedirectToAction("Open", "Jobs");
        }
    }
}
