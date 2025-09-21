using Microsoft.AspNetCore.Mvc;

namespace JobFair.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "กรุณากรอกชื่อผู้ใช้และรหัสผ่าน");
                return View();
            }

            var u = username.Trim().ToLowerInvariant();
            var p = password.Trim().ToLowerInvariant();

            if (u == "admin" && p == "admin")
            {
                HttpContext.Session.SetString("Role", "Admin");
                return RedirectToAction("Dashboard", "Admin"); // ➜ ไปหน้าแอดมิน
            }
            else if (u == "student" && p == "student")
            {
                HttpContext.Session.SetString("Role", "Student");
                return RedirectToAction("Register", "Student"); // ➜ ไปหน้าลงทะเบียนนักศึกษา
            }

            // ผิดพลาด
            ModelState.AddModelError("", "ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง (เดโม: admin/admin หรือ student/student)");
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Open", "Jobs");
        }
    }
}
