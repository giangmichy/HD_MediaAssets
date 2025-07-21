using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Reports.Aggregates;

namespace HD.Station.Contents.Reports.Models
{
    public class ContentRunLogItemViewModel : ReportItem
    {
        public string? ProgrammeName { get; set; }
        public string Code { get; set; }
        public string ContentName { get; set; }
        public string? DepartmentName { get; set; }
        public string BroadcastDateStr {get;set;}
        public string? PercentMaterials { get; set; }
        public DateTimeOffset BroadcastDate { get; set; }
       
    }
}

