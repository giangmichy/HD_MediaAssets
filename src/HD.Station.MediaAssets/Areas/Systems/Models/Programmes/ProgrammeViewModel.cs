using HD.Station.Data.MediaAssets;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Systems.Models.Programmes
{
    public class ProgrammeViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(256)]
        public string Code { get; set; }

        [StringLength(256)]
        public string Name { get; set; }

        [StringLength(2048)]
        public string Description { get; set; }

        public bool Disabled { get; set; }

        [Timestamp]
        public byte[] Revision { get; set; }

        public static ProgrammeViewModel FromModel(Programme Programme)
        {
            return new ProgrammeViewModel
            {
                Id = Programme.Id,
                Code = Programme.Code,
                Name = Programme.Name,
                Description = Programme.Description,
                Disabled = Programme.Disabled,
                Revision = Programme.Revision
            };
        }

        public Programme ToModel()
        {
            return new Programme
            {
                Id = this.Id,
                Name = this.Name,
                Code = this.Code,
                Description = this.Description,
                Disabled = this.Disabled,
                Revision = this.Revision
            };
        }
    }
}