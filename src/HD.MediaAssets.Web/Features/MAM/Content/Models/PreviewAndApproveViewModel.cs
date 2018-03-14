using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.MediaAssets.Models
{
    public class PreviewAndApproveViewModel
    {
		public Guid ContentId { get; set; }
		public Guid WorkflowId { get; set; }
        public List<Core.Data.Asset> AssetVMs { get; set; }
        public string ProviderId { get; set; }
	}
}