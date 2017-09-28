using System;
using System.Collections.Generic;

namespace HD.MediaAssets.ApplicationCore.Entities
{
    public partial class Areas
    {
        public Areas()
        {
            Assets = new HashSet<Content>();
        }

        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Index { get; set; }

        public virtual ICollection<Content> Assets { get; set; }
    }
}
