using System;
using System.Collections.Generic;

namespace HD.Station.MediaAssets.Core.Data
{
    public partial class Content
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string ProductName { get; set; }
        public string ProductModel { get; set; }
        public int BlockDuration { get; set; }
        public DateTime CreateTime { get; set; }
		public DateTime? EndDate { get; set; }
		public Guid TypeId { get; set; }
        public Guid? RegisterId { get; set; }
        public Guid? ProducerId { get; set; }        
        public Guid? ProductGroupId { get; set; }
        public bool? Approve { get; set; }
        public DateTime? ApproveEndDate { get; set; }
        public Guid? LastProductModel { get; set; }
        public string Text { get; set; }         

		public bool IsApproved
		{
			get
			{
				return Approve.HasValue ? Approve.Value : false ;
			}
		}
	}
}
