using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.MediaAssets.Core.Data
{
    public class Asset
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string FileName { get; set; }
        public Guid? ContentId { get; set; }
        public Guid? AssetTypeId { get; set; }
        public AssetType AssetType { get; set; }
        public long? PackageSize { get; set; }
        public DateTimeOffset? UploadedDate { get; set; }
        public virtual bool IsActivated { get; set; }
        public MediaStatus Status { get; set; }
        public string MimeType { get; set; }
        public virtual List<AssetLocator> AssetLocators { get; set; }
    }
}
