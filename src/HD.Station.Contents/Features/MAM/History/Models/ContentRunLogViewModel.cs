using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Features.MAM.History.Models
{
    public class ContentRunLogViewModel
    {
        public string? ProgrammeName { get; set; }
        public string Code { get; set; }
        public string ContentName { get; set; }
        public string? DepartmentName { get; set; }
        public string BroadcastDateStr => BroadcastDate.ToString("HH:mm dd/MM/yyyy");
        public DateTimeOffset BroadcastDate { get; set; }

        public ContentRunLogViewModel() { }
    }

    public class ContentRunLogExportViewModel
    {
        public IEnumerable<ContentRunLogViewModel> Data { get; set; }

        public Dictionary<string, Dictionary<string, List<ContentRunLogViewModel>>> GroupedContent { get; set; }
        public ContentRunLogFilter Filter { get; set; }

    }
}
