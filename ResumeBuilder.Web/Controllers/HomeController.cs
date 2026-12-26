using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ResumeBuilder.Web.Models;

namespace ResumeBuilder.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        // Если пользователь авторизован — сразу в список резюме
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Resumes");
        }

        // Если не авторизован — на страницу входа
        return RedirectToAction("Login", "Account");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}