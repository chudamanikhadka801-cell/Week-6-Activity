using Microsoft.AspNetCore.Mvc;

namespace Tutorial6Ex2.Controllers
{
    public class HomeController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
