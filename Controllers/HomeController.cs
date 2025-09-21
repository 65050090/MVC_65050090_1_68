using Microsoft.AspNetCore.Mvc;

namespace JobFair.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}
