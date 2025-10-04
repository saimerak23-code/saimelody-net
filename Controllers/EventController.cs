using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using saiapi.Models;
using saiapi.Dtos;
using Microsoft.AspNetCore.Cors;
using System.ComponentModel;

namespace saiapi.Controllers;

public class EventController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private SaiEventCrud _SaiEventCrud;
    public EventController(ILogger<HomeController> logger)
    {
        _logger = logger;
        _SaiEventCrud = new SaiEventCrud("");
    }

    public IActionResult Index()
    {
        return View();
    }

//[EnableCors]
    public IActionResult GetEvents(string centerId, string q = "")
    {
        _SaiEventCrud = new SaiEventCrud(centerId);
        return Json(_SaiEventCrud.GetEvents(q));
    }

//[EnableCors]
    public IActionResult GetActiveEvents(string centerId, string q = "")
    {
        _SaiEventCrud = new SaiEventCrud(centerId);
        return Json(_SaiEventCrud.GetActiveEvents(q));
    }

    public IActionResult AddEvent([FromBody] SaiEventDto evnt)
    {
        _SaiEventCrud = new SaiEventCrud(evnt.CenterId);
        return Json(_SaiEventCrud.AddSaiEvent(evnt));
    }
    
    public IActionResult EditEvent([FromBody] SaiEventDto evnt)
    {
        _SaiEventCrud = new SaiEventCrud(evnt.CenterId);
        return Json(_SaiEventCrud.EditSaiEvent(evnt));
    }

    public IActionResult DeleteEvent([FromBody] SaiEventDto evnt)
    {
        _SaiEventCrud = new SaiEventCrud(evnt.CenterId);
        return Json(_SaiEventCrud.DeleteEvent(evnt.EventId));
    }

}
