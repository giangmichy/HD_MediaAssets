using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HD.Station.MediaAssets.Data
{
    public class ContentActiveAsset
    {
        public Guid Id { get; set; }
        public Guid ContentId { get; set; }
        public Guid AssetTypeId { get; set; }
        public Guid ActiveAssetId { get; set; }

        [ForeignKey(nameof(AssetTypeId))]
        public virtual AssetType AssetType { get; set; }
        [ForeignKey(nameof(ActiveAssetId))]
        public virtual Asset ActiveAsset { get; set; }
    }
}
