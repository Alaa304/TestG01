using Microsoft.AspNetCore.Mvc;
using TestG01.Models;

namespace TestG01.Controllers
{
    public class MoviseController : Controller
    {

        public string Index()
        {
            return "Hello from MovieController";
        }
        [HttpGet]//=>شغالين ع Browser
        public IActionResult GetMovie(int? id)
        {
            if (id == 0)
            {
                return BadRequest();
            }
            else if (id > 0 && id < 100)
            {
                return Content($"Movie id={id}");
            }
            else
            {
                return NotFound();
            }
        }
        public IActionResult TestRedirectAction()
        {
         return Redirect("https://localhost:44372/Movise/GetMovie/10");
        }
        [HttpGet]
        public IActionResult TestModelBinding(Movie movie)
        {
            return Content($"Movie with Id :{movie.Id}, Movie with Title :{movie.Title}");
        }
    }
}
