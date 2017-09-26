using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class TemplateItemAssetTypeRequestViewModel
	{
		public Guid Id { get; set; }
		public Guid TemplateItemId { get; set; }
		public Guid AssetTypeId { get; set; }
		public string AssetTypeName { get; set; }
		public int? MinCount { get; set; }
		public int? MaxCount { get; set; }
	}
}
