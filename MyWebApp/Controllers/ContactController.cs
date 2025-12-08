using Microsoft.AspNetCore.Mvc;
using MyWebApp.Models;

namespace MyWebApp.Controllers
{
    public class ContactController : Controller
    {
        private readonly AppDbContext _db;

        public ContactController(AppDbContext db)
        {
            _db = db;
        }

      
        public IActionResult Index()
        {
            return View();
        }

  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Send(ContactForm model)
        {
            
            if (string.IsNullOrWhiteSpace(model.Name) || model.Name.Length < 2)
            {
                TempData["Error"] = "Укажите корректное имя";
                return RedirectToAction("Index", "Home");
            }

            if (string.IsNullOrWhiteSpace(model.Email) || !model.Email.Contains("@") || !model.Email.Contains("."))
            {
                TempData["Error"] = "Укажите корректный email";
                return RedirectToAction("Index", "Home");
            }

            if (string.IsNullOrWhiteSpace(model.Message) || model.Message.Length < 10)
            {
                TempData["Error"] = "Сообщение слишком короткое";
                return RedirectToAction("Index", "Home");
            }

            model.CreateDate = DateTime.Now;
            _db.ContactForms.Add(model);
            _db.SaveChanges();

            TempData["Success"] = "Спасибо! Сообщение отправлено.";
            return RedirectToAction("Index", "Home");
        }
    }
}