using HD.TVAD.ApplicationCore.Entities.MediaAsset;
using System;
using System.Collections.Generic;

namespace HD.TVAD.ApplicationCore.Entities
{
    public partial class ContentDocument
    {
        public ContentDocument()
        {
            AssetDocumentFiles = new HashSet<AssetDocumentFile>();
            AssetDocumentLinksDocument = new HashSet<AssetDocumentLink>();
            AssetDocumentLinksOriginDocument = new HashSet<AssetDocumentLink>();
        }

        public Guid Id { get; set; }
        public Guid ContentId { get; set; }
        public Guid TypeId { get; set; }
        public int? Approve { get; set; }
        public string ApproveNote { get; set; }
        public Guid AssetId { get; set; }

        public virtual ICollection<AssetDocumentFile> AssetDocumentFiles { get; set; }
        public virtual ICollection<AssetDocumentLink> AssetDocumentLinksDocument { get; set; }
        public virtual ICollection<AssetDocumentLink> AssetDocumentLinksOriginDocument { get; set; }
        public virtual Content Content { get; set; }
        public virtual DocumentType Type { get; set; }
        public virtual Asset Asset { get; set; }
    }
}
