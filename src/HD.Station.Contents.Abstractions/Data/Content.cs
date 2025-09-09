using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HD.Data;
using HD.Station.HumanResource;
using HD.Station.MediaAssets;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HD.Station.Contents.Data
{
    [JsonObject]
    public partial class Content : Entity, IIdentifiable<Guid>, ICloneable
    {
        public Content()
        {
            ContentSubjects = new HashSet<ContentSubject>();
        }
        public Guid Id { get; set; }
        [MaxLength(256)]
        public string Code { get; set; }
        [MaxLength(256)]
        [Required]
        public string Name { get; set; }
        public long Duration { get; set; }
        public Guid? ContentTypeId { get; set; }
        public Guid? ContentEditionId { get; set; }
        public string? CreatedUser { get; set; }
        public string? ModifiedUser { get; set; }
        public Guid ProgrammeId { get; set; }
        public Guid? OUId { get; set; }
        public string? Description { get; set; }
        public MediaStatus Status { get; set; }
        public bool Archived { get; set; }
        public byte[]? Revision { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset? BroadcastDate { get; set; }
        public DateTimeOffset? RemovedDate { get; set; }
        public string? RemovedUser { get; set; }
        public virtual ContentType? ContentType { get; set; }
        public virtual Programme? Programme { get; set; }
        public Guid? ParentId { get; set; }

        [ForeignKey(nameof(OUId))]
        public virtual Groups? Group { get; set; }

        public virtual ContentEpisode? Episode { get; set; }

        public virtual OTT? OTT { get; set; }

        public bool IsLive { get; set; }

        public virtual ICollection<ContentSubject>? ContentSubjects { get; set; }

        public virtual ICollection<ContentGenre>? ContentGenres { get; set; }
        public virtual ICollection<ContentChannel>? ContentChannels { get; set; }
        public virtual ICollection<ContentHasTags>? ContentHasTags { get; set; }

        public int RunCount { get; set; }
        public DateTimeOffset? LastRun { get; set; }

        [Column(nameof(Properties))]
        public string? SerializedProperties
        {
            get
            {
                return Properties.ToString();
            }
            set
            {
                Properties = JsonConvert.DeserializeObject<JObject>(string.IsNullOrEmpty(value) ? "{}" : value);
            }
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }

    public partial class Content
    {
        [NotMapped]
        public bool IsLockedForEditing { get => GetProperty<bool>(); set => SetProperty(value); }
        [NotMapped]
        public string? Rating { get => GetProperty<string>(); set => SetProperty(value); }
        [NotMapped]
        public bool IsLockedForRawIngest { get => GetProperty<bool>(); set => SetProperty(value); }
        [NotMapped]
        public bool IsLockedForBooking { get => GetProperty<bool>(); set => SetProperty(value); }
        [NotMapped]
        public bool IsFinalFileAvailable { get => GetProperty<bool>(); set => SetProperty(value); }
    }
}
