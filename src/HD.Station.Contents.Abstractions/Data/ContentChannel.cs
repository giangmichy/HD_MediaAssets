using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace HD.Station.Contents.Data
    {
    public partial class ContentChannel
    {
        public Guid Id { get; set; }
        public Guid ContentId { get; set; }
        public Guid ChannelId { get; set; }

        public virtual Channel? Channel { get; set; }
    }
}
