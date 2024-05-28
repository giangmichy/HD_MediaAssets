using System;
using System.Collections.Generic;
using System.Text;
using HD.Station.Audit;
using HD.Station.ComponentModel.DataAnnotations;
using HD.Station.Contents.Data;
using HD.Station.Contents.Manager;
using HD.Station.MediaAssets.Data;

namespace HD.Station.Contents.Features.MAM.History.Models
{
    public class HistoryContentModel
    {
        [GridDisplay(Width = 100)]
        public string Action { get; set; }
        [GridDisplay]
        public string Description { get; set; }
        [GridDisplay(Template = "HH:mm:ss dd/MM/yyyy zz", Width = 200)]
        public DateTimeOffset? DateTime { get; set; }        
        [GridDisplay(Width = 200)]
        public string? User { get; set; }
        [Hidden]
        public DateTime Date {  get; set; }
        [Hidden]
        public virtual ContentLog ContentLog { get; set; }
        [Hidden]
        public virtual AuditInfo Audit { get; set; }
        [Hidden]
        public string[] AuditProperties { get; set; }
        [Hidden]
        public virtual Data.ContentDeleted ContentDeleted { get; set; }
        [Hidden]
        public virtual AssetDownload AssetDownload { get; set; }
        [Hidden]
        public virtual Data.AssetDeleted AssetDeleted { get; set; }
        [Hidden]
        public virtual ContentRunLogs ContentRunLogs { get; set; }
    }

    public class DownloadStatusContextual
    {
        public string Name { get; set; }
        public string Contextual { get; set; }
    }
}
