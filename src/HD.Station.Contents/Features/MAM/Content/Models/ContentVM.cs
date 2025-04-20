using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;
using HD.Station.Contents.Data;
using HD.Station.HumanResource;
using HD.Station.MediaAssets;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HD.Station.Contents.Features.MAM.Contents.Models
{
    [JsonObject]
    public class ContentVM
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string TitleVI { get; set; }
        public long Duration { get; set; }
        public string? DurationStr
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
        public string? ContentTypeName { get; set; }
        public string? CreatedUser { get; set; }
        public string? ModifiedUser { get; set; }
        public Guid ProgrammeId { get; set; }
        public string? ProgrammeName { get; set; }
        public string? ProgrammeGroupName {  get; set; }
        public string? Description { get; set; }
        public MediaStatus Status { get; set; }
        public bool HasActiveAsset { get; set; }
        public long PackageSize { get; set; }
        public bool Archived { get; set; }
        public byte[] Revision { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset? BroadcastDate { get; set; }
        public Guid? LastContentId { get; set; }
        public Guid? OUId { get; set; }
        public string? RemovedUser { get; set; }
        public DateTimeOffset? RemovedDate { get; set; }
        public virtual Groups Group { get; set; }
        public string? GroupName { get => Group?.Name ?? ""; }
        public ContentEpisode? ContentEpisode { get; set; }
        public OTT? OTT { get; set; }
        public bool IsLive { get; set; }

        public virtual IEnumerable<Subject> Subjects { get; set; }
        public string? SubjectsName => string.Join(", ", Subjects?.Select(s => s.Name) ?? new string[] { });

        public string? MaterialStatus { get => GetProperty<string>(); set => SetProperty(value); }
        public virtual string MaterialStatusDescription { get; set; }
        public virtual string MaterialStatusContextual { get; set; }
        public bool Approved { get; set; }
        public string? Approver { get; set; }
        public string? ApproveComment { get; set; }
        public Guid ThumbnailAssetId { get => GetProperty<Guid>(); }
        public string? SerializedProperties {
            get
            {
                return Properties.ToString();
            }
            set
            {
                Properties = JsonConvert.DeserializeObject<JObject>(string.IsNullOrEmpty(value) ? "{}" : value);
            }
        }

        public bool NowShowing { get; set; }

        public bool IsNew { get; set; }

        public string? ChannelName { get; set; }
        [NotMapped]
        [JsonIgnore]
        public virtual JObject Properties { get; set; } = new JObject();
        protected virtual T GetProperty<T>(Func<T> defaultValue = null, [CallerMemberName] string name = null)
        {
            var item = Properties[name];
            return item != null ? item.ToObject<T>() : defaultValue != null ? defaultValue() : default;
        }

        protected virtual T GetProperty<T>(Type type, Func<T> defaultValue = null, [CallerMemberName] string name = null)
        {
            var item = Properties[name];
            return item != null ? (T)item.ToObject(type) : defaultValue != null ? defaultValue() : default;
        }

        protected virtual void SetProperty(object value, [CallerMemberName] string name = null)
        {
            Properties = Properties ?? new JObject();
            Properties[name] = value != null ? JToken.FromObject(value) : JValue.CreateNull();
        }

        public int Score { get; set; }
    }
}
