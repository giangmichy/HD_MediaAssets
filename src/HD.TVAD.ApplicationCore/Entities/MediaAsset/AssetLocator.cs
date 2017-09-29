using System;
using System.Collections.Generic;

namespace HD.MediaAssets.ApplicationCore.Entities.MediaAsset
{
    public partial class AssetLocator
    {
        public AssetLocator()
        {
            
        }
        public Guid Id { get; set; }        
        public Guid AssetId { get; set; }
        public string ContainerMineType { get; set; }
        public Guid StorageLocationId { get; set; }
        public DateTime UploadedDate { get; set; }
        public string Path { get; set; }
        public long Revision { get; set; }

        public virtual Asset Asset { get; set; }
        public virtual StorageLocation StorageLocation { get; set; }
        public virtual MineType MineType { get; set; }
    }
}
