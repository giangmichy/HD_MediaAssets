using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace HD.Station.Contents.Data {
    public partial class ContentGenre {
        public Guid Id { get; set; }
        public Guid ContentId { get; set; }
        public Guid GenreId { get; set; }

        [ForeignKey(nameof(GenreId))]
        public virtual Genre Genre { get; set; }
    }
}
