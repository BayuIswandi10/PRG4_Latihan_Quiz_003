using Microsoft.AspNetCore.Mvc;

namespace PRG4_Latihan_Quiz_003.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
