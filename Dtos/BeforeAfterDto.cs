using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace saiapi.Dtos;

public class BeforeAfterDto
{
    public Dictionary<string, string> GetBeforeItems
    {
        get
        {
            return new Dictionary<string, string>
            {
                ["om"] = "OM",
                ["gayathri"] = "Gayathri Matra",
                ["saigayathri"] = "Sai Gayathri",
                ["multifaith"] = "Multi Faith",
            };
        }
    }

    public Dictionary<string, string> GetAfterItems
    {
        get
        {
            return new Dictionary<string, string>
            {
                ["asathoma"] = "Asathoma",
                ["omtatsat"] = "Om Tat Sat Sri",
                ["silence"] = "Silence",
                ["aarthienglish"] = "Aarthi English",
                ["aarthisanskrit"] = "Aarthi Sanskrit",
                ["vibhuthi"] = "Vibhuthi",
                ["omshanthi3"] = "Om Shanthi Shanthi Shanthihi",
                ["thoughtforday"] = "Thought for the Day",
                ["multifaith"] = "Multi Faith",
            };
        }
    }
}

public class BeforeDto
{
    public string Codes { get; set; }
    public string FName { get; set; }
    public int Times { get; set; }
    public int OrderId { get; set; }
}

public class AfterDto
{
    public string Codes { get; set; }
    public string FName { get; set; }
    public int OrderId { get; set; }
}
