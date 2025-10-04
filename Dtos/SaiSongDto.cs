using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using saiapi.Controllers;
using System.Text.Json.Serialization;

namespace saiapi.Dtos;

public class SaiSongDto
{
    [Key]
    [JsonPropertyName("songId")]
    public string SongId { get; set; } = string.Empty;

    [JsonPropertyName("eventId")]
    public string EventId { get; set; } = string.Empty;

    [JsonPropertyName("centerId")]
    public string CenterId { get; set; } = string.Empty;

    [JsonPropertyName("songTitle")]
    public string SongTitle { get; set; } = string.Empty;

    [JsonPropertyName("songLyrics")]
    public string SongLyrics { get; set; } = string.Empty;

    [JsonPropertyName("songMeaning")]
    public string SongMeaning { get; set; } = string.Empty;

    [JsonPropertyName("sungByName")]
    public string SungByName { get; set; } = string.Empty;

    [JsonPropertyName("sungByEmail")]
    public string SungByEmail { get; set; } = string.Empty;

    [JsonPropertyName("scale")]
    public string Scale { get; set; } = string.Empty;

    [JsonPropertyName("songOrder")]
    public int SongOrder { get; set; }
}

public class SaiSongOrderDto
{
    public string SongId { get; set; } = string.Empty;
    public int SongOrder { get; set; }
}

public class SaiSongCrud
{
    private string FileName;
    private string SongPath;
    public SaiSongCrud(string centerId, string eventId)
    {
        SongPath = Path.Combine(HomeController.SWebRootPath, "songs", centerId);
        if (!Directory.Exists(SongPath))
            Directory.CreateDirectory(SongPath);
        FileName = System.IO.Path.Combine(SongPath, $"{eventId}.json");
        if (!File.Exists(FileName))
        {
            using (FileStream fs = File.Create(FileName))
            {
                Console.WriteLine($"File '{FileName}' created successfully.");
            }
        }
        Console.WriteLine(FileName);
    }

    public List<SaiSongDto> GetSongs()
    {
        if (!Path.Exists(FileName))
            return [];
        string s = System.IO.File.ReadAllText(FileName);
        if (string.IsNullOrEmpty(s))
            return [];
        List<SaiSongDto> songs = JsonConvert.DeserializeObject<List<SaiSongDto>>(s);
        songs = (songs == null || songs.Count == 0) ? [] : [.. songs.OrderBy(x => x.SongOrder)];
        return songs;
    }

    public KeyValuePair<bool, string> AddSongs(SaiSongDto songDto)
    {
        List<SaiSongDto> songs = [];
        int order = 0;
        try
        {
            string s = System.IO.File.ReadAllText(FileName);
            if (string.IsNullOrEmpty(s))
            {
                songs = [];
            }
            else
            {
                songs = JsonConvert.DeserializeObject<List<SaiSongDto>>(s);
                order = songs.Max(x => x.SongOrder);
            }
            if (songs.Any(x => x.SongId == songDto.SongId))
                return new KeyValuePair<bool, string>(false, "Bhajan is already signed up by another singer");
            songDto.SongOrder = order + 1;
            songs.Add(songDto);
            songs = [.. songs.OrderBy(x => x.SongOrder)];
            string sJson = JsonConvert.SerializeObject(songs);
            using (StreamWriter writer = new(FileName))
            {
                writer.Write(sJson);
            }
            return new KeyValuePair<bool, string>(true, "Bhajan sign-up is successfull");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine(e.StackTrace);
            return new KeyValuePair<bool, string>(false, "Bhajan could not signed up, contatct support");
        }
    }

    public KeyValuePair<bool, string> EditSongs(SaiSongDto songDto)
    {
        List<SaiSongDto> songs = [];
        try
        {
            string s = System.IO.File.ReadAllText(FileName);
            if (string.IsNullOrEmpty(s))
            {
                songs = [];
            }
            else
            {
                songs = JsonConvert.DeserializeObject<List<SaiSongDto>>(s);
            }
            SaiSongDto songExisting = songs.Where(x => x.SongId == songDto.SongId).FirstOrDefault();
            songDto.SongOrder = songExisting.SongOrder;
            if (songExisting != null)
            {
                songs.Remove(songExisting);
                songs.Add(songDto);
            }
            songs = (songs == null || songs.Count == 0) ? [] : [.. songs.OrderBy(x => x.SongOrder)];
            string sJson = JsonConvert.SerializeObject(songs);
            using (StreamWriter writer = new(FileName))
            {
                writer.Write(sJson);
            }
            return new KeyValuePair<bool, string>(true, "Bhajan Sign-Up has been updated.");
        }
        catch (Exception)
        {
            return new KeyValuePair<bool, string>(true, "Error Signing up Bhajan. Contact Support."); ;
        }
    }

    public KeyValuePair<bool, string> DeleteSongs(SaiSongDto songDto)
    {
        List<SaiSongDto> songs = [];
        try
        {
            string s = System.IO.File.ReadAllText(FileName);
            if (string.IsNullOrEmpty(s))
            {
                songs = [];
            }
            else
            {
                songs = JsonConvert.DeserializeObject<List<SaiSongDto>>(s);
            }
            SaiSongDto songExisting = songs.Where(x => x.SongId == songDto.SongId).FirstOrDefault();
            if (songExisting != null)
            {
                songs.Remove(songExisting);
            }
            songs = (songs == null || songs.Count == 0) ? [] : [.. songs.OrderBy(x => x.SongOrder)];
            string sJson = JsonConvert.SerializeObject(songs);
            using (StreamWriter writer = new(FileName))
            {
                writer.Write(sJson);
            }
            return new KeyValuePair<bool, string>(true, "Bhajan Sign-Up has been removed"); ;
        }
        catch (Exception)
        {
            return new KeyValuePair<bool, string>(true, "Error remocing Bhajan Sign Up. Contact Support."); ; ;
        }
    }

    public KeyValuePair<bool, string> OrderSongs(List<SaiSongOrderDto> songDtos)
    {
        List<SaiSongDto> songs = [];
        List<SaiSongDto> rsongs = [];
        try
        {
            string s = System.IO.File.ReadAllText(FileName);
            if (string.IsNullOrEmpty(s))
            {
                songs = [];
            }
            else
            {
                songs = JsonConvert.DeserializeObject<List<SaiSongDto>>(s);
            }
            foreach (SaiSongDto song in songs)
            {
                SaiSongOrderDto order = songDtos.Where(x => x.SongId == song.SongId).FirstOrDefault();
                song.SongOrder = order.SongOrder;
                SaiSongDto rsong = song;
                rsongs.Add(rsong);
            }
            string sJson = JsonConvert.SerializeObject(rsongs);
            using (StreamWriter writer = new(FileName))
            {
                writer.Write(sJson);
            }
            return new KeyValuePair<bool, string>(true, "Bhajan Sign-Up has been removed"); ;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new KeyValuePair<bool, string>(true, "Error re-ordering Bhajan. Contact Support."); ; ;
        }
    }

}
