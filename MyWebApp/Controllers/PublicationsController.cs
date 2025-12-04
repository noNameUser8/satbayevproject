using Microsoft.AspNetCore.Mvc;

namespace MyWebApp.Controllers
{
    public class PublicationsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
