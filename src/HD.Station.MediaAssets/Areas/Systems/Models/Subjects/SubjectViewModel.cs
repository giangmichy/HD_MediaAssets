using HD.Station.Data.MediaAssets;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Systems.Models.Subjects
{
    public class SubjectViewModel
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

        public static SubjectViewModel FromModel(Subject Subject)
        {
            return new SubjectViewModel
            {
                Id = Subject.Id,
                Name = Subject.Name,
                Description = Subject.Description,
                Disabled = Subject.Disabled,
                Revision = Subject.Revision
            };
        }

        public Subject ToModel()
        {
            return new Subject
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