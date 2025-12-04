using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MyWebApp.Models;
using System.Security.Claims;

namespace MyWebApp.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly IStringLocalizer<AccountController> _localizer;
        private readonly ILogger<AccountController> _logger;   // ЛОГГЕР

        public AccountController(
            IStringLocalizer<AccountController> localizer,
            ILogger<AccountController> logger)                 // Внедряем логгер
        {
            _localizer = localizer;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpGet]
        public IActionResult Register() => View();

        // РЕГИСТРАЦИЯ
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Регистрация не прошла валидацию | IP: {IP}",
                    HttpContext.Connection.RemoteIpAddress);
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, model.Name ?? "Новый пользователь"),
                new Claim(ClaimTypes.Email, model.Email),
                new Claim(ClaimTypes.Role, "User"),
                new Claim("FullName", model.Name ?? "Пользователь")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTime.UtcNow.AddDays(30)
                });

            _logger.LogInformation("УСПЕШНАЯ РЕГИСТРАЦИЯ + АВТОВХОД | Email: {Email} | Имя: {Name} | IP: {IP}",
                model.Email, model.Name, HttpContext.Connection.RemoteIpAddress);

            TempData["SuccessMessage"] = "Регистрация успешна! Добро пожаловать!";
            return RedirectToAction("Index", "Home");
        }

        // ВХОД
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Валидация входа не пройдена | Email: {Email} | IP: {IP}",
                    model.Email, HttpContext.Connection.RemoteIpAddress);
                return View(model);
            }

            var validUsers = new (string Email, string Password, string Name, string Role)[]
            {
                ("olga@app.kz",    "12345678", "Ольга",   "Admin"),
                ("madina@app.kz",  "12345678", "Мадина",  "Uzer"),
                ("fatima@app.kz",  "12345678", "Фатима",  "Uzer")
            };

            var user = validUsers.FirstOrDefault(u =>
                string.Equals(u.Email, model.Email, StringComparison.OrdinalIgnoreCase) &&
                u.Password == model.Password);

            if (user != default)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Name),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role)
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal,
                    new AuthenticationProperties
                    {
                        IsPersistent = model.RememberMe,
                        ExpiresUtc = DateTime.UtcNow.AddDays(60)
                    });

                _logger.LogInformation("УСПЕШНЫЙ ВХОД | Пользователь: {Name} ({Email}) | Роль: {Role} | RememberMe: {Remember} | IP: {IP}",
                    user.Name, user.Email, user.Role, model.RememberMe, HttpContext.Connection.RemoteIpAddress);

                return LocalRedirect(returnUrl ?? "~/");
            }

            _logger.LogWarning("НЕУДАЧНЫЙ ВХОД | Email: {Email} | IP: {IP}",
                model.Email, HttpContext.Connection.RemoteIpAddress);

            ModelState.AddModelError("", "Неверный email или пароль");
            return View(model);
        }

        // ВЫХОД
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value ?? "неизвестно";
            var name = User.Identity?.Name ?? "неизвестно";

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            _logger.LogInformation("ВЫХОД ИЗ СИСТЕМЫ | Пользователь: {Name} ({Email}) | IP: {IP}",
                name, email, HttpContext.Connection.RemoteIpAddress);

            return RedirectToAction("Index", "Home");
        }

        // СМЕНА ЯЗЫКА
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetLanguage(string culture, string returnUrl = "/")
        {
            Response.Cookies.Append(
                ".AspNetCore.Culture",
                $"c={culture}|uic={culture}",
                new CookieOptions { Expires = DateTimeOffset.Now.AddYears(1) }
            );

            _logger.LogInformation("СМЕНА ЯЗЫКА | На: {Culture} | Пользователь: {User} | IP: {IP}",
                culture, User.Identity?.Name ?? "Гость", HttpContext.Connection.RemoteIpAddress);

            return LocalRedirect(returnUrl);
        }
    }
}