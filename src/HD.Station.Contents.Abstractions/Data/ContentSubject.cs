using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace HD.Station.Contents.Data {
    public partial class ContentSubject
    {
        public Guid Id { get; set; }
        public Guid ContentId { get; set; }
        public Guid SubjectId { get; set; }

        [IgnoreDataMember]
        public virtual Content Content { get; set; }
        public virtual Subject Subject { get; set; }
    }
}
