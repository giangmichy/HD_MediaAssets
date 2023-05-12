using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Contents.Dashboard.ViewComponents.Models
{
   public class GeneralReportModel
    {
        public int ContentTotal { get; set; }
        public int ContentCreatedToday { get; set; }
        public int ContentCreatedThisYear { get; set; }
        public IEnumerable<GeneralReportContent> ContentsRecent { get; set; }
    }
    public class GeneralReportContent
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? CreatedUser { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? Programme { get; set; }
    }
}
