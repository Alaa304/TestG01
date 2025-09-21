using Microsoft.AspNetCore.Mvc;

namespace TestG01.Controllers
{
    public class AcountController : Controller
    {
        public IActionResult LognIn()
        {
            return View();
        }
        public IActionResult Register()
        {
            return View();
        }
    }
}
