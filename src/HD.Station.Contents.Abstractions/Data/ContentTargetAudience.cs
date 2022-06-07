using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HD.Station.Contents.Data {
    public partial class ContentTargetAudience
    {
        public Guid Id { get; set; }
        public Guid ContentId { get; set; }
        public Guid TargetAudienceId { get; set; }        
    }
}
