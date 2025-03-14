using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HD.Station.Contents.Data {
    public partial class Channel {
        public Channel() {
            ProgrammeChannels = new HashSet<ProgrammeChannel>();
        }
        public Guid Id { get; set; }
        [Required]
        public string Code { get; set; }
        [Required]
        public string Name { get; set; }
        public string? Description { get; set; }
        public bool Disabled { get; set; }
        public byte[]? Revision { get; set; }
        public Guid? AgencyId { get; set; }
        public virtual Agency? Agency { get; set; }

        public virtual AccountInfo? AccoutInfo { get; set; }
        
        public virtual ICollection<ProgrammeChannel>? ProgrammeChannels { get; set; }

    }
}
