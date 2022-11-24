using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace HD.Station.Contents.Data
    {
    public partial class ProgrammeGenre
    {
        public Guid Id { get; set; }
        public Guid ProgrammeId { get; set; }
        public Guid GenreId { get; set; }

        [IgnoreDataMember]
        public virtual Programme? Programme { get; set; }
        public virtual Genre? Genre { get; set; }
    }
}
