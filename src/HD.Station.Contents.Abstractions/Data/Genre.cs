using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace HD.Station.Contents.Data {
    public partial class Genre
    {
        public Genre() {
            ProgrammeGenres = new HashSet<ProgrammeGenre>();
        }

        public Guid Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }
        public long Duration { get; set; }
        public bool Disabled { get; set; }
        public byte[]? Revision { get; set; }
        [IgnoreDataMember]
        public virtual ICollection<ProgrammeGenre>? ProgrammeGenres { get; set; }

        public Guid? ParentId { get; set; }
        [ForeignKey(nameof(ParentId))]
        public Genre? Parent { get; set; }
    }
}
