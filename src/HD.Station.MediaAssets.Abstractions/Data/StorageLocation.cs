using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.MediaAssets.Core.Data
{
    public class StorageLocation
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public StorageType StorageType { get; set; }
        public string StorageTypeDescription => StorageType.DisplayValue();
    }
}
