using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using HD.Data;

namespace HD.Station.Contents.Data
{
    public class ContentLog : IIdentifiable<Guid>
    {
        [Key] 
        public Guid Id { get; set; }
        public Guid ContentId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public DateTimeOffset? CreatedDate { get; set; }
        public string? User { get; set; }
    }
}
