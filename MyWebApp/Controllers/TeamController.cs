
using Microsoft.AspNetCore.Mvc;
using MyWebApp.Models;

namespace MyWebApp.Controllers
{
    public class TeamController : Controller
    {
        private AppDbContext db;
        public TeamController(AppDbContext db)
        {
            this.db = db;
        }

        public IActionResult Index()
        {
            List<Team> teams = db.Teams.ToList();

            return View(teams);
        }
    }
}
