using System;
using System.Collections.Generic;

namespace HD.Station.Content.Core.Data
{
    public partial class ContentDocument
    {
        public Guid Id { get; set; }
        public Guid ContentId { get; set; }
        public Guid TypeId { get; set; }
        public int? Approve { get; set; }
        public string ApproveNote { get; set; }
        public Guid AssetId { get; set; }
        public Asset Asset { get; set; }
    }
}
