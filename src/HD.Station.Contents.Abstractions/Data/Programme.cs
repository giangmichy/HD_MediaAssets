using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using System.Text;
using HD.Data;

namespace HD.Station.Contents.Data
{
    public partial class Programme: IAuditable
    {
        public Programme() {
            Content = new HashSet<Content>();
            ProgrammeChannels = new HashSet<ProgrammeChannel>();
            ProgrammeWorkflows = new HashSet<ProgrammeWorkflow>();
            ProgrammeGenres = new HashSet<ProgrammeGenre>();
        }
        public Guid Id { get; set; }
        [Required]
        public string Code { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public long Duration { get; set; }
        public string? Description{ get; set; }
        public string? NowShowingName{ get; set; }
        public bool Disabled { get; set; }
        public string? Color { get; set; }
        public byte[]? Revision { get; set; }
       
        [IgnoreDataMember]
        public virtual ICollection<Content>? Content { get; set; }
        public virtual ICollection<ProgrammeChannel>? ProgrammeChannels { get; set; }
        public virtual ICollection<ProgrammeGenre>? ProgrammeGenres { get; set; }
        public virtual ICollection<ProgrammeWorkflow>? ProgrammeWorkflows { get; set; }
        public string? CreatedUser { get ; set ; }
        public string? ModifiedUser { get ; set ; }
        public DateTimeOffset? CreatedDate { get ; set ; }
        public DateTimeOffset? ModifiedDate { get ; set ; }

        public DateTimeOffset? StartDateTime { get; set; }
        public DateTimeOffset? EndDateTime { get; set; }

        public bool NowShowing { get; set; }
        public bool IsUseMultiPlatform { get; set; }
        public Guid? ProgrammeGroupId { get; set; }
        [ForeignKey(nameof(ProgrammeGroupId))]
        public virtual ProgrammeGroup? ProgrammeGroup { get; set; }
    }
}
