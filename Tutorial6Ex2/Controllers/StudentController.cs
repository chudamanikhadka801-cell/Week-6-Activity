
using Microsoft.AspNetCore.Mvc;
using System.Web;
namespace Tutorial6Ex2.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            return Content("Welcome to the Student Homepage");
        }
    }
}
