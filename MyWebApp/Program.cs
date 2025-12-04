using FluentValidation;
using Hotel.ATR.Web.First.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using MyWebApp.Models;
using Serilog;
using System;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<BlockYandexBrowserAttribute>();
});

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console(
        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File(
        path: "logs/log-.txt",                    
        rollingInterval: RollingInterval.Day,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateBootstrapLogger();

builder.Host.UseSerilog();



builder.Services.AddControllersWithViews()
    .AddViewLocalization();

var cultures = new[] { "kk-KZ", "ru-RU", "en-US" };
builder.Services.AddLocalization(opts => opts.ResourcesPath = "Resources");

builder.Services.Configure<RequestLocalizationOptions>(opts =>
{
    var supportedCultures = cultures.Select(c => new CultureInfo(c)).ToList();
    opts.DefaultRequestCulture = new RequestCulture("ru-RU");
    opts.SupportedCultures = supportedCultures;
    opts.SupportedUICultures = supportedCultures;
});

//настройка посредника для подключения к БазеДанных
string conn = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppIdentityDbContext>(options =>
options.UseSqlServer(conn));


string conn2 = builder.Configuration.GetConnectionString("BaseConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer(conn2));

//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("BaseConnection")));


//настройка Identity для работы с 1- класслм AppUser 2- выбор посредника для работы с БД
//builder.Services
//    .AddIdentity<AppUser, IdentityRole>()
//    .AddEntityFrameworkStores<AppIdentityDbContext>()
//    .AddDefaultTokenProviders();

//builder.Services.ConfigureApplicationCookie(opts => opts.LoginPath = "/Account/Login");


builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        options.Cookie.SecurePolicy = CookieSecurePolicy.None;  // для http://localhost
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

//приложение
var app = builder.Build();

 //Middleware 
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();   // ← обязательно до UseAuthorization!
app.UseAuthorization();

app.UseRequestLocalization();  // ← локализация

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();