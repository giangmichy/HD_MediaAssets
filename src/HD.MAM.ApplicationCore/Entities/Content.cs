using System;
using System.Collections.Generic;

namespace HD.TVAD.ApplicationCore.Entities
{
    public partial class Content
    {
        public Content()
        {
            AssetDocuments = new HashSet<ContentDocument>();
            Versions = new HashSet<Version>();
        }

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

        public virtual ICollection<ContentDocument> AssetDocuments { get; set; }
        
		public virtual ICollection<Version> Versions { get; set; }
    //    public virtual Areas Area { get; set; }
        public virtual Content LastProductModelNavigation { get; set; }
        public virtual ICollection<Content> InverseLastProductModelNavigation { get; set; }
		public virtual Producer Producer { get; set; }
        public virtual ProductGroup ProductGroup { get; set; }
        public virtual Register Register { get; set; }
        public virtual ContentType Type { get; set; }		

		public bool IsApproved
		{
			get
			{
				return Approve.HasValue ? Approve.Value : false ;
			}
		}
	}
}
