using Microsoft.AspNetCore.Mvc;

namespace Bollipalli_Gopichand_8981927_FinalExam.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}