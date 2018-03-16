using System;
using System.Collections.Generic;

namespace HD.Station.Content.Core.Data
{
    public partial class ProductGroup
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Guid? ParentId { get; set; }
        public string ParentName { get; set; }
    }
}
