using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using saiapi.Models;
using saiapi.Dtos;
using Newtonsoft.Json;
using System.Text.RegularExpressions;

namespace saiapi.Controllers;

public class SongController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private SaiSongCrud _SaiSongCrud;
    private SaiEventCrud _SaiEventCrud;
    public SongController(ILogger<HomeController> logger)
    {
        _logger = logger;
        _SaiSongCrud = new SaiSongCrud("", "");
        _SaiEventCrud = new SaiEventCrud("");
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult GetSongs(string centerId, string eventId)
    {
        _SaiSongCrud = new SaiSongCrud(centerId, eventId);
        return Json(_SaiSongCrud.GetSongs());
    }

    public IActionResult AddSong([FromBody] SaiSongDto songDto)
    {
        _SaiSongCrud = new SaiSongCrud(songDto.CenterId, songDto.EventId);
        var result = _SaiSongCrud.AddSongs(songDto);
        return Json(result);
    }

    public IActionResult EditSong([FromBody] SaiSongDto songDto)
    {
        _SaiSongCrud = new SaiSongCrud(songDto.CenterId, songDto.EventId);
        var result = _SaiSongCrud.EditSongs(songDto);
        return Json(result);
    }

    public IActionResult DeleteSong([FromBody] SaiSongDto songDto)
    {
        _SaiSongCrud = new SaiSongCrud(songDto.CenterId, songDto.EventId);
        var result = _SaiSongCrud.DeleteSongs(songDto);
        return Json(result);
    }
    public IActionResult OrderSong([FromBody] List<SaiSongOrderDto> songDtos, string centerId, string eventId)
    {
        string sJson = JsonConvert.SerializeObject(songDtos);
        _SaiSongCrud = new SaiSongCrud(centerId, eventId);
        var result = _SaiSongCrud.OrderSongs(songDtos);
        return Json(result);
    }

    public IActionResult Export(string centerId, string eventId)
    {
        _SaiSongCrud = new SaiSongCrud(centerId, eventId);
        _SaiEventCrud = new SaiEventCrud(centerId);
        SaiEventDto ev = _SaiEventCrud.GetEvents("").Where(x => x.EventId == eventId).FirstOrDefault();
        string pattern = "[^a-zA-Z0-9\\s]";
        string eventName = Regex.Replace(ev.EventName, pattern, "");
        eventName = eventName + " " + ev.EventDate.ToString("dd MMM yyyy") + " " + ev.EventDate.ToString("HH mm");
        var songs = _SaiSongCrud.GetSongs();
        MemoryStream ms = new GeneratePdf().GetSongPdf(songs, eventName);
        Response.Headers.Append("Content-Disposition", "inline; filename=" + eventName + ".pdf");
        return File(ms, "application/pdf");
    }
}
