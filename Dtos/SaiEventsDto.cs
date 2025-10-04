using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using saiapi.Controllers;

namespace saiapi.Dtos;

public class SaiEventDto
{
    [Key]
    public string EventId { get; set; } = string.Empty;
    public string CenterId { get; set; } = string.Empty;
    public string EventName { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
}

public class SaiEventCrud
{
    private string fileName;
    private string EventPath;
    public SaiEventCrud(string centerId)
    {
        EventPath = Path.Combine(HomeController.SWebRootPath, "events");
        if (!Directory.Exists(EventPath))
            Directory.CreateDirectory(EventPath);
        fileName = System.IO.Path.Combine(EventPath, $"{centerId}.json");
        if (!File.Exists(fileName))
        {
            using (FileStream fs = File.Create(fileName))
            {
                Console.WriteLine($"File '{fileName}' created successfully.");
            }
        }
        Console.WriteLine(fileName);
    }
    public List<SaiEventDto> GetEvents(string eventName)
    {
        if (!Path.Exists(fileName))
            return [];
        string s = System.IO.File.ReadAllText(fileName);
        if (string.IsNullOrEmpty(s))
            return [];
        List<SaiEventDto> events = JsonConvert.DeserializeObject<List<SaiEventDto>>(s);
        if (!string.IsNullOrEmpty(eventName))
            events = events.Where(x => x.EventName.ToLower().Contains(eventName.ToLower())).ToList();
        return events;
    }

    public List<SaiEventDto> GetActiveEvents(string eventName)
    {
        List<SaiEventDto> events = GetEvents(eventName);
        events = events.Where(x => x.EventDate.Date >= DateTime.Now.Date).ToList();
        return events;
    }

    public KeyValuePair<string, List<SaiEventDto>> AddSaiEvent(SaiEventDto dto)
    {
        List<SaiEventDto> events = GetEvents(string.Empty);
        string msg = string.Empty;
        if (events.Any(x => x.EventName.Equals(dto.EventName, StringComparison.CurrentCultureIgnoreCase)))
        {
            return new KeyValuePair<string, List<SaiEventDto>>("Event already exists, try a new event name", events);
        }
        SaiEventDto eDto = new()
        {
            EventId = Guid.NewGuid().ToString(),
            EventName = dto.EventName,
            EventDate = dto.EventDate,
            CenterId = dto.CenterId
        };
        events.Add(eDto);
        string output = JsonConvert.SerializeObject(events);
        try
        {
            using (StreamWriter writer = new(fileName))
            {
                writer.Write(output);
            }
            msg = "Event Added Successfully";
        }
        catch (Exception e)
        {
            msg = e.ToString();
        }
        return new KeyValuePair<string, List<SaiEventDto>>(msg, GetActiveEvents(""));
    }

    public KeyValuePair<string, List<SaiEventDto>> EditSaiEvent(SaiEventDto dto)
    {
        Console.WriteLine(JsonConvert.SerializeObject(dto));
        string msg = string.Empty;
        List<SaiEventDto> events = GetEvents(string.Empty);
        SaiEventDto evDto = events.Where(x => x.EventId == dto.EventId).FirstOrDefault();
        //events = events.Where(x => x.EventId != dto.EventId).ToList();
        evDto.EventName = dto.EventName;
        evDto.EventDate = dto.EventDate;
        string output = JsonConvert.SerializeObject(events);
        try
        {
            using (StreamWriter writer = new(fileName))
            {
                writer.Write(output);
            }
            msg = "Event Updated Successfully";
        }
        catch (Exception e)
        {
            msg = e.ToString();
        }
        return new KeyValuePair<string, List<SaiEventDto>>(msg, GetActiveEvents(""));
    }

    public KeyValuePair<string, List<SaiEventDto>> DeleteEvent(string eventId)
    {
        string msg = string.Empty;
        List<SaiEventDto> events = GetEvents(string.Empty);
        if (events.Any(x => x.EventId.Equals(eventId, StringComparison.CurrentCultureIgnoreCase)))
        {
            events = events.Where(x => x.EventId != eventId).ToList();
            string output = JsonConvert.SerializeObject(events);
            try
            {
                using (StreamWriter writer = new(fileName))
                {
                    writer.Write(output);
                }
                msg = "Event Deleted Successfully";
            }
            catch (Exception e)
            {
                msg = e.ToString();
            }
            return new KeyValuePair<string, List<SaiEventDto>>(msg, GetActiveEvents(""));
        }
        else
        {
            return new KeyValuePair<string, List<SaiEventDto>>("Event is not accessible to delete. Contact Support", GetActiveEvents(""));
        }
    }
}
