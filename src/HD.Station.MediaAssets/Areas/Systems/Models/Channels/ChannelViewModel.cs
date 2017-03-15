using HD.Station.Data.MediaAssets;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Systems.Models.Channels
{
    public class ChannelViewModel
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

        public static ChannelViewModel FromModel(Channel Channel)
        {
            return new ChannelViewModel
            {
                Id = Channel.Id,
                Code = Channel.Code,
                Name = Channel.Name,
                Description = Channel.Description,
                Disabled = Channel.Disabled,
                Revision = Channel.Revision
            };
        }

        public Channel ToModel()
        {
            return new Channel
            {
                Id = this.Id,
                Code = this.Code,
                Name = this.Name,
                Description = this.Description,
                Disabled = this.Disabled,
                Revision = this.Revision
            };
        }
    }
}