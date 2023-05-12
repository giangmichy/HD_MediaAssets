using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Contents.Dashboard.ViewComponents.Models
{
    public class ContentReportEditModel
    {
        public int CountOfDay { get; set; }
        public int CountOfMonth { get; set; }
        public int CountOfYear { get; set; }
        public IDictionary<string, int> GroupContentByYear { get; set; }
    }
    public class GroupByYearContentModel
    {
        public int Count { get; set; }
        public string? Year { get; set; }
    } 
}
