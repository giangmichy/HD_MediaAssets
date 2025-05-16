using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.MediaAssets.Data;
using HD.Station.MediaAssets;

namespace HD.Station.Contents.Features.MAM.Contents.Models
{
    public class SensitiveDataExport
    {
        public Guid ContentId { get; set; }
        public string ContentCode { get; set; }
        public string ContentName { get; set; }
        public List<SensitiveObject> SensitiveObjects { get; set; }

    }
    public class SensitiveObject
    {
        public Guid? AssetId { get; set; }
        public SceneType SceneType { get; set; }
        public long? StartOffset { get; set; }
        public long? Duration { get; set; }
        public string StartOffsetString => TimeCodeHelper.FromMiliseconds(StartOffset, null).ToString();
        public double? XCenterCoordinates { get; set; }
        public double? YCenterCoordinates { get; set; }

    }
}
