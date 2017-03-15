using HD.Station.Data.MediaAssets;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Systems.Models.TargetAudiences
{
    public class TargetAudienceViewModel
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

        public static TargetAudienceViewModel FromModel(TargetAudience TargetAudience)
        {
            return new TargetAudienceViewModel
            {
                Id = TargetAudience.Id,
                Name = TargetAudience.Name,
                Description = TargetAudience.Description,
                Disabled = TargetAudience.Disabled,
                Revision = TargetAudience.Revision
            };
        }

        public TargetAudience ToModel()
        {
            return new TargetAudience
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