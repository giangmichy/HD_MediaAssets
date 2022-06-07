using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HD.Station.Contents.Data
{
    public class ContentRunLogs
    {
        [Key]
        public Guid Id { get; set; }
        public Guid ContentId { get; set; }
        public string Code { get; set; }
        public DateTimeOffset DateTime { get; set; }
        public string Channel { get; set; }
        public string Issuer { get; set; }
        public Guid? CorrelationId { get; set; }

        [ForeignKey(nameof(ContentId))]
        public virtual Content Content { get; set; }
    }
}
