using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Contents
{
    public class AssetAudit
    {
        public Guid AuditId { get; set; }
        public DateTimeOffset DateTime { get; set; }
        public string App { get; set; }
        public string State { get; set; }
        public object Entity { get; set; }
        public string User { get; set; }
        public string Database { get; set; }
        public string Schema { get; set; }
        public string Table { get; set; }
        public Dictionary<string, object> KeyValues { get; set; }
        public Dictionary<string, object> OriginalValues { get; set; }
        public Dictionary<string, object> CurrentValues { get; set; }
    }
}
