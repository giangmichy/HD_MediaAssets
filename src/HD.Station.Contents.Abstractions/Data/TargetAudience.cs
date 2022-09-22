using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HD.Station.Contents.Data
    {
    public partial class TargetAudience
    {
        public Guid Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string? Description { get; set; }
        public bool Disabled { get; set; }
        public byte[]? Revision { get; set; }
    }
}
