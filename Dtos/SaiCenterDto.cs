using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using saiapi.Controllers;

namespace saiapi.Dtos;

public class SaiCenterDto
{
    [Key]
    public string CenterId { get; set; } = string.Empty;
    public string CenterName { get; set; } = string.Empty;
}

public class SaiCenterCrud
{
    private readonly string fileName = "";
    public SaiCenterCrud()
    {
        fileName = System.IO.Path.Combine(HomeController.SWebRootPath, "center.json");
        if (!File.Exists(fileName))
        {
            using (FileStream fs = File.Create(fileName))
            {
                Console.WriteLine($"File '{fileName}' created successfully.");
            }
        }
        Console.WriteLine(fileName);
    }
    public List<SaiCenterDto> GetCenters()
    {
        List<SaiCenterDto> centers = [];
        try
        {
            string s = System.IO.File.ReadAllText(fileName);
            if (string.IsNullOrEmpty(s) || !Path.Exists(fileName))
            {
                return [];
            }
            centers = JsonConvert.DeserializeObject<List<SaiCenterDto>>(s);
            return [.. centers.OrderBy(x => x.CenterName)];
        }
        catch (Exception)
        {
            return centers;
        }

    }
    public string AddSaiCenter(string name)
    {
        List<SaiCenterDto> centers = GetCenters();
        name = string.Concat(name.Where(c => !char.IsWhiteSpace(c)));
        if (centers.Any(x => x.CenterName.Equals(name, StringComparison.CurrentCultureIgnoreCase)))
        {
            return "Center already exists";
        }
        SaiCenterDto dto = new()
        {
            CenterId = Guid.NewGuid().ToString(),
            CenterName = name
        };
        centers.Add(dto);
        string output = JsonConvert.SerializeObject(centers);
        //System.IO.File.WriteAllText(fileName, output);
        try
        {
            using (StreamWriter writer = new(fileName))
            {
                writer.Write(output);
            }
            return "Center added successfully";
        }
        catch (Exception e)
        {
            return e.ToString();
        }
    }

    public string EditSaiCenter(string centerId, string name)
    {
        List<SaiCenterDto> centers = GetCenters();
        name = string.Concat(name.Where(c => !char.IsWhiteSpace(c)));
        if (centers.Any(x => x.CenterName.Equals(name, StringComparison.Ordinal) && x.CenterId != centerId))
        {
            return "Center already exists";
        }
        centers = [.. centers.Where(x => x.CenterId != centerId)];
        SaiCenterDto dto = new()
        {
            CenterId = centerId,
            CenterName = name
        };
        centers.Add(dto);
        string output = JsonConvert.SerializeObject(centers);
        try
        {
            using (StreamWriter writer = new(fileName))
            {
                writer.Write(output);
            }
            return "Center Updated successfully";
        }
        catch (Exception e)
        {
            return e.ToString();
        }
    }
}
