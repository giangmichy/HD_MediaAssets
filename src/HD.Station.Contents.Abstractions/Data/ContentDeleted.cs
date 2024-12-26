using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using HD.Station.HumanResource;
using HD.Station.MediaAssets;

namespace HD.Station.Contents.Data
{
    public class ContentDeleted
    {
        [Key]
        public Guid Id { get; set; }
        [MaxLength(256)]
        public string Code { get; set; }
        [MaxLength(256)]
        [Required]
        public string Name { get; set; }
        public long Duration { get; set; }
        public Guid? ContentTypeId { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }
        public Guid ProgrammeId { get; set; }
        public Guid? OUId { get; set; }
        public string? Description { get; set; }
        public MediaStatus Status { get; set; }
        public bool Archived { get; set; }
        [NotMapped]
        public byte[] Revision { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset? BroadcastDate { get; set; }
        public DateTimeOffset? RemovedDate { get; set; }
        public string RemovedUser { get; set; }
        //public virtual ContentType ContentType { get; set; }
        //public virtual Programme Programme { get; set; }

        //[ForeignKey(nameof(OUId))]
        //public virtual Groups Group { get; set; }

        //public virtual ContentEpisode Episode { get; set; }

        public bool IsLive { get; set; }

        //public virtual ICollection<ContentSubject> ContentSubjects { get; set; }
        //public virtual ICollection<ContentOrganizationalUnit> ContentOrganizationalUnits { get; set; }

        public int RunCount { get; set; }
        public DateTimeOffset? LastRun { get; set; }
        public DateTimeOffset LastModified { get; set; }
    }
}
