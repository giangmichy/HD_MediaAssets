using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using HD.Station.Contents.Data;
using HD.Station.MediaAssets;
using Newtonsoft.Json;

namespace HD.Station.Contents.Features.MAM.Contents.Models
{
    [JsonObject]
    public class ContentStatisticalMaterialViewModel : Entity
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public long Duration { get; set; }
        public string DurationStr
        {
            get
            {
                var tc = new TimeCode();
                tc.FromMiliSecond(Duration);
                return tc.ToHDString();
            }
            set { }
        }
        public Guid? ContentTypeId { get; set; }
        public string ContentTypeName { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }
        public Guid ProgrammeId { get; set; }
        public string ProgrammeName { get; set; }
        public string Description { get; set; }
        public MediaStatus Status { get; set; }
        public bool HasActiveAsset { get; set; }
        public long PackageSize { get; set; }
        public bool Archived { get; set; }
        public byte[] Revision { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset? BroadcastDate { get; set; }
        public Guid? LastContentId { get; set; }
        public ContentExtensionViewModel ContentEpisode { get; set; }

        public virtual IEnumerable<Subject> Subjects { get; set; }
        public string SubjectsName => string.Join(", ", Subjects?.Select(s => s.Name) ?? new string[] { });

        public virtual string MaterialStatus { get; set; }
        public virtual string MaterialStatusDescription { get; set; }
        public virtual string MaterialStatusContextual { get; set; }
        public virtual DateTimeOffset? MaterialStatusLastModified { get; set; }
        public virtual DateTimeOffset? MaterialDate { get; set; }
        public virtual string MaterialStatusModifiedUser { get; set; }
        public virtual string MaterialUser { get; set; }
        //public Guid ThumbnailAssetId { get => GetProperty<Guid>(); }
    }
}
