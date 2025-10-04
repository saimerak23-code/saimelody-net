using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using saiapi.Models;
using saiapi.Dtos;

namespace saiapi.Controllers;

public class CenterController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private SaiCenterCrud _SaiCenterCrud;
    public CenterController(ILogger<HomeController> logger)
    {
        _logger = logger;
        _SaiCenterCrud = new SaiCenterCrud();
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult GetCenters()
    {
        return Json(_SaiCenterCrud.GetCenters());
    }

    public IActionResult AddCenter(string name)
    {
        string msg = _SaiCenterCrud.AddSaiCenter(name);
        List<SaiCenterDto> centers = _SaiCenterCrud.GetCenters();
        var result = new
        {
            msg,
            centers
        };
        return Json(result);
    }

    public IActionResult EditCenter(string centerid, string name)
    {
        string msg = _SaiCenterCrud.EditSaiCenter(centerid, name);
        List<SaiCenterDto> centers = _SaiCenterCrud.GetCenters();
        var result = new
        {
            msg,
            centers
        };
        return Json(result);
    }

    public IActionResult Privacy()
    {
        return View();
    }
}
