using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.MediaAssets.Core.Data
{
    public class AssetLocator
    {
        public Guid Id { get; set; }
        public Guid AssetId { get; set; }
        public string Path { get; set; }
        public string MimeType { get; set; }
        public StorageLocation StorageLocation { get; set; }
        public ILocationInfo StorageLocationAccess { get; set; }
    }
}
