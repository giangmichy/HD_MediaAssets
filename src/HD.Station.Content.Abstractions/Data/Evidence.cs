using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Content.Core.Data
{
    public partial class Evidence
    {      

        public Guid Id { get; set; }
        public Guid ChannelId { get; set; }
        public Guid AssetTypeId { get; set; }
        public DateTimeOffset RecordTime { get; set; }
        public Guid AssetId { get; set; }
        public string AssetName { get; set; }
        public string FileName { get; set; }
        public string Path { get; set; }
        public DateTimeOffset UploadedDate { get; set; }
    }
}
