using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HD.Station.Contents.Censorship
{
    [Table(nameof(ApprovalLevel), Schema = "Censorship")]
    public class ApprovalLevel
    {
        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? MessageTemplate { get; set; }
        public string? RoleName { get; set; }
    }
}
