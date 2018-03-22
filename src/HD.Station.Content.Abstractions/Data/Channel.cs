using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Content.Core.Data
{
    public partial class Channel
    {        
        public Guid Id { get; set; }
        public string TimeBandBaseName { get; set; }
        public string TimeBandBaseDescription { get; set; }
        public Guid? TimeBandBaseParentId { get; set; }        
    }
}
