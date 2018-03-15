using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.MediaAssets.Data
{
    public class AssetFilterProfile
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string SerializedString { get; set; }
        public DateTimeOffset LastEdited { get; set; }
        public Guid? LastEditedUserId { get; set; }
    }
}
