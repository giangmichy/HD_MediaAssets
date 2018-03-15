using System;
using System.Collections.Generic;

namespace HD.Station.MediaAssets.Core.Data
{
    public partial class Producer
    {        
        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
