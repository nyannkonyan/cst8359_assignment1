using Microsoft.AspNetCore.Mvc;

namespace assignment1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
