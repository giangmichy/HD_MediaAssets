using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HD.Station.Contents.Data
{
    public partial class ContentType
    {
        public ContentType() {
            Contents = new HashSet<Content>();
        }
        public Guid Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        public virtual ICollection<Content>? Contents { get; set; }
    }
}
