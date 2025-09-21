using Microsoft.AspNetCore.Mvc;
using TestG01.Models;

namespace TestG01.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
             return View();// return view with thw same name as action method
            //return View("MyView"); // return view with the specified name
           // return View(new Movie());// return view with model
            // return View("MyView", new Movie());// return view with the specified name and model
        }
        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult About_Us()
        {
            return View();
        }
        public IActionResult Contact_Us()
        {
            return View();
        }

    }
}
