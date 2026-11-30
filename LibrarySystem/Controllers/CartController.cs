using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}