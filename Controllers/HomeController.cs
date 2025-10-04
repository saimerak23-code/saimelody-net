using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using saiapi.Models;

namespace saiapi.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    public static string SWebRootPath = string.Empty;
    public static string ImageRootPath = string.Empty;
    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult TestPath()
    {
        return Json(SWebRootPath);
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
