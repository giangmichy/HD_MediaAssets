using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HD.Station.Contents.Censorship
{
    [Table(nameof(ApprovalType), Schema = "Censorship")]
    public class ApprovalType
    {
        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }

    }
}
