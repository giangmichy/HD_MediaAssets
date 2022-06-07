using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Contents.Features.MAM.Contents.Models
{
    public class PreviewAndApproveViewModel {
        public Guid ContentId { get; set; }
        public Guid WorkflowId { get; set; }
        public List<MediaAssets.Models.AssetModel> AssetVMs { get; set; }
        public string ProviderId { get; set; }
    }
}
