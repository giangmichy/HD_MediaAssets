using System;
using System.Collections.Generic;

namespace HD.Station.MediaAssets.Entities
{
    public partial class ProductGroup
    {
        public ProductGroup()
        {
            Assets = new HashSet<Content>();            
        }

        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Guid? ParentId { get; set; }

        public virtual ICollection<Content> Assets { get; set; }
        public virtual ProductGroup Parent { get; set; }
        public virtual ICollection<ProductGroup> InverseParent { get; set; }
    }
}
