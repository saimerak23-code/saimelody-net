using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace saiapi.Dto
{
    public class Results
    {
        public Result[] result { get; set; }
    }

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class RelatedItem
    {
        public string id { get; set; }
        public string title { get; set; }
        public string type { get; set; }
        public string thumbUrl { get; set; }
        public string description { get; set; }
    }

    public class Result
    {
        public string id { get; set; }
        public string title { get; set; }
        public DateTime publishDate { get; set; }
        public string thumbnail { get; set; }
        public string description { get; set; }
        public string info { get; set; }
        public string remark { get; set; }
        public List<RelatedItem> relatedItems { get; set; }
        public bool isEnabled { get; set; }
        public bool isEmaildToUsers { get; set; }
    }

    public class Root
    {
        public List<Result> result { get; set; }
        public object error { get; set; }
    }


}