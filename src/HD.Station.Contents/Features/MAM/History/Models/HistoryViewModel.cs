using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Contents.Features.MAM.History.Models
{
    public class HistoryViewModel
    {
        public Guid AssetId { get; set; }
        public string AssetName { get; set; }
        public DateTimeOffset Date { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public string User { get; set; }
        public HistoryType ChangeType { get; set; }

    }

    public enum HistoryType
    {
        Download,
        Inserted,
        Modified,
        Delete
    }
}
