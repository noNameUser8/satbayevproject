using MyWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace MyWebApp.Controllers
{
    public class HomeController : Controller
    {
        //[BlockYandexBrowser]
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            
            _logger.LogInformation("Открыта главная страница | Пользователь: {User} | IP: {IP}",
                User.Identity?.IsAuthenticated == true ? User.Identity.Name : "Гость",
                HttpContext.Connection.RemoteIpAddress);

            if (!User.Identity.IsAuthenticated)
            {
                return View(new LoginViewModel());
            }
            return View();
        }

        public IActionResult Privacy()
        {
            _logger.LogInformation("Открыта страница Privacy | Пользователь: {User}",
                User.Identity?.Name ?? "Гость");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken] 
        public IActionResult SetLanguage(string culture, string returnUrl)
        {
            if (string.IsNullOrWhiteSpace(culture))
            {
                _logger.LogWarning("Попытка смены языка с пустым значением culture | IP: {IP}",
                    HttpContext.Connection.RemoteIpAddress);
                return LocalRedirect(returnUrl ?? "/");
            }

            var allowedCultures = new[] { "kk-KZ", "ru-RU", "en-US" };
            if (!allowedCultures.Contains(culture))
            {
                _logger.LogWarning("Попытка установить недопустимую культуру: {Culture} | IP: {IP}",
                    culture, HttpContext.Connection.RemoteIpAddress);
                return LocalRedirect(returnUrl ?? "/");
            }

            Response.Cookies.Append(
                ".AspNetCore.Culture",
                $"c={culture}|uic={culture}",
                new CookieOptions { Expires = DateTimeOffset.Now.AddYears(1) }
            );

            var userName = User.Identity?.IsAuthenticated == true ? User.Identity.Name : "Гость";
            _logger.LogInformation("Язык успешно изменён на {Culture} | Пользователь: {User} | IP: {IP}",
                culture, userName, HttpContext.Connection.RemoteIpAddress);

            return LocalRedirect(returnUrl ?? "/");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;

            _logger.LogError("Ошибка на странице! RequestId: {RequestId} | Путь: {Path} | Пользователь: {User}",
                requestId,
                HttpContext.Request.Path,
                User.Identity?.Name ?? "Гость");

            return View(new ErrorViewModel { RequestId = requestId });
        }
    }
}