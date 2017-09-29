using System;
using System.Collections.Generic;

namespace HD.MediaAssets.ApplicationCore.Entities.MediaAsset
{
    public partial class StorageLocation
    {
        public StorageLocation()
        {
            
        }
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }  
        public string Path { get; set; }
        public string UncPath { get; set; }
        public int? StorageType { get; set; }
        public string StorageTypeDescription { get; set; }
        public Guid? StorageId { get; set; }
        public Guid? AssetTypeId { get; set; }
    }
}
