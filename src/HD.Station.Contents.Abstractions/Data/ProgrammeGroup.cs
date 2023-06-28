using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HD.Station.Contents.Data
{
    [DisplayName("Programme Group")]
    public partial class ProgrammeGroup
    {
        public ProgrammeGroup() {
        }
        public Guid Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string? Description { get; set; }
        public bool Disabled { get; set; }
        public string? CreatedUser { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset? LastModified { get; set; }
        public string? LastModifiedUser { get; set; }
        public DateTimeOffset? StartDateTime { get; set; }
        public DateTimeOffset? EndDateTime { get; set; }
    }
}
