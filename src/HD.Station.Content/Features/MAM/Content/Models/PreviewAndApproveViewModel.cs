using HD.Station.MediaAssets.Core.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Content.Models
{
    public class PreviewAndApproveViewModel
    {
		public Guid ContentId { get; set; }
		public Guid WorkflowId { get; set; }
        public List<Asset> AssetVMs { get; set; }
        public string ProviderId { get; set; }
	}
}