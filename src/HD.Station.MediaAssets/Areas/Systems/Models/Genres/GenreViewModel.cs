using HD.Station.Data.MediaAssets;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Systems.Models.Genres
{
    public class GenreViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(256)]
        public string Name { get; set; }

        [StringLength(2048)]
        public string Description { get; set; }

        public bool Disabled { get; set; }

        [Timestamp]
        public byte[] Revision { get; set; }

        public static GenreViewModel FromModel(Genre genre)
        {
            return new GenreViewModel
            {
                Id = genre.Id,
                Name = genre.Name,
                Description = genre.Description,
                Disabled = genre.Disabled,
                Revision = genre.Revision
            };
        }

        public Genre ToModel()
        {
            return new Genre
            {
                Id = this.Id,
                Name = this.Name,
                Description = this.Description,
                Disabled = this.Disabled,
                Revision = this.Revision
            };
        }
    }
}