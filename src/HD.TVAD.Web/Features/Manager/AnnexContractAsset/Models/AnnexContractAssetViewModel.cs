using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class AnnexContractAssetViewModel
	{
		public Guid Id { get; set; }
		public Guid AnnexContractId { get; set; }
		public Guid AssetId { get; set; }
		public Guid PriceTypeDetailId { get; set; }
		public string Content { get; set; }
		public decimal? Price { get; set; }

		public string AssetCode { get; set; }
		public string AssetProductName { get; set; }
		public int AssetBlockDuration { get; set; }
		public string PriceTypeDetailName { get; set; }
	}
}
