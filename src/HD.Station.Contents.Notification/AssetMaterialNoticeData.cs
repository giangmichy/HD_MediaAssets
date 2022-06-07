using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Notification
{
    public class AssetMaterialNoticeData
    {
        public Guid AssetId { get; set; }
        public Guid ContentId { get; set; }
        public string MaterialStatus { get; set; }
    }
}
