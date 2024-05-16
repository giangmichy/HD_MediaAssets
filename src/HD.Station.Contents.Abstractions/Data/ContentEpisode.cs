using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using HD.Data;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HD.Station.Contents.Data
{
    [JsonObject]
    public class ContentEpisode: Entity, IIdentifiable<Guid>, IIndexAccessible, ICloneable
    {
        public Guid Id { get; set; }
        public Guid? ContentSeriesId { get; set; }
        public int EpisodeNumber { get; set; }
        public int RunsCount { get; set; }
        public string? TitleEN { get; set; }
        public string? TitleVI { get; set; }
        public string? SubtitleEN { get; set; }
        public string? SubtitleVI { get; set; }
        public string? SummaryEN { get; set; }
        public string? SummaryVI { get; set; }
        public string? ShortSummaryEN { get; set; }
        public string? ShortSummaryVI { get; set; }
        public string? Director { get; set; }
        public string? Cast { get; set; }
        public string? ScriptWriter { get; set; }
        public string? Camera { get; set; }
        public int? YearProduction { get; set; }

        [Column(nameof(Properties))]
        public string SerializedProperties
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

        [JsonIgnore]
        public virtual Content Content { get; set; }

        public object Clone() {
            return this.MemberwiseClone();
        }
    }
}
