using System;
using System.Collections.Generic;

namespace HD.MediaAssets.ApplicationCore.Entities.MediaAsset
{
    public partial class Asset
    {
        public Asset()
        {
            Scenes = new HashSet<Scene>();
            AssetLocators = new HashSet<AssetLocator>();
        }

        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid? ContentId { get; set; }
        public Guid? AssetTypeId { get; set; }
        public Guid? MediaAssetId { get; set; }
        public string FileName { get; set; }
        public string OriginFileName { get; set; }
        public string MineType { get; set; }
        public long? PackageSize { get; set; }
        public DateTime? UploadedDate { get; set; }
        public long Revision { get; set; }
        public Guid? ReferenceAssetId { get; set; }
        public int? ReferenceIndex { get; set; }

        public virtual Asset ReferenceAsset { get; set; }
        public virtual AssetType AssetType { get; set; }
        public virtual MediaAsset MediaAsset { get; set; }
        public virtual MineType MineTypeObj { get; set; }
        public virtual ICollection<Scene> Scenes { get; set; } 
        public virtual ICollection<AssetLocator> AssetLocators { get; set; }
    }
}
