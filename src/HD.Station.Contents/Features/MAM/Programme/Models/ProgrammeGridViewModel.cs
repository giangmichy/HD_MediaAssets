using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using HD.Station.Contents.Data;

namespace HD.Station.Contents.Models
{
    public class ProgrammeGridViewModel
    {
        public Guid Id { get; set; }
        [Required]
        public string Code { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public long Duration { get; set; }
        public string? Description { get; set; }
        public string? NowShowingName { get; set; }
        public bool Disabled { get; set; }
        public string? Color { get; set; }
        public byte[]? Revision { get; set; }

        public virtual ICollection<RefModel>? ProgrammeChannels { get; set; }
        public virtual ICollection<RefModel>? ProgrammeGenres { get; set; }
        public virtual ICollection<RefModel>? ProgrammeWorkflows { get; set; }
        public string? CreatedUser { get; set; }
        public string? ModifiedUser { get; set; }
        public DateTimeOffset? CreatedDate { get; set; }
        public DateTimeOffset? ModifiedDate { get; set; }

        public DateTimeOffset? StartDateTime { get; set; }
        public DateTimeOffset? EndDateTime { get; set; }

        public bool NowShowing { get; set; }
        public bool IsUseMultiPlatform { get; set; }
        public Guid? ProgrammeGroupId { get; set; }
        public virtual ProgrammeGroup? ProgrammeGroup { get; set; }
        public string ChannelsName { get; set; }
        public string GenresName => string.Join(", ", ProgrammeGenres?.Select(a => a.Name));
    }

    public class RefModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
}
