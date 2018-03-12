using System;
using System.Collections.Generic;

namespace HD.TVAD.ApplicationCore.Entities
{
    public partial class DocumentType
    {
        public DocumentType()
        {
            AssetDocuments = new HashSet<ContentDocument>();
            ProductGroupDocumentRequests = new HashSet<ProductGroupDocumentRequest>();
        }

        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }

        public virtual ICollection<ContentDocument> AssetDocuments { get; set; }
        public virtual ICollection<ProductGroupDocumentRequest> ProductGroupDocumentRequests { get; set; }
        public virtual DocumentType Parent { get; set; }
        public virtual ICollection<DocumentType> InverseParent { get; set; }
    }
}
