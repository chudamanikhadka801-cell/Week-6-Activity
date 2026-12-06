
using Microsoft.AspNetCore.Mvc;
using System.Web;
namespace Tutorial6Ex2.Controllers
{
    public class CampusController : Controller
    {
        public IActionResult Overview()
        {
            return Content("Welcome to our campus. We provide quality education and a good learning environment.");
        }

        public IActionResult Locations()
        {
            return Content("Our campuses are located in different places to provide educational opportunities.");
        }
    }
}
