using System;
using System.Collections.Generic;
using System.Text;
using HD.Data;
using HD.Station.Contents.Data;
using HD.Station.MediaAssets.Models;

namespace HD.Station.Contents.Models
{
    public class AdvanceFilterModel : Entity, IIdentifiable<Guid>
    {
        public string? SearchText { get; set; } // from AssetFilter
        public bool WholeWord { get; set; } // from AssetFilter
        public bool Prefix { get; set; } // from AssetFilter
        public string? TitleVI {  get; set; }
        public DateTimeOffset? CreatedDate { get; set; }
        public DateTimeOffset? BroadcastDate { get; set; }
        public DateTimeOffset? StartDate { get; set; }
        public DateTimeOffset? EndDate { get; set; }
        public DateTimeOffset? StartBroadcastDate { get; set; }
        public DateTimeOffset? EndBroadcastDate { get; set; }
        public Guid[]? SubjectIds { get; set; }
        public Guid[]? ProgrammeIds { get; set; }
        public Guid[]? ProgrammeGroupIds { get; set; }
        public Guid[]? GenreIds { get; set; }
        public Guid[]? GroupIds { get; set; }
        public Guid? ChannelId { get; set; }
        public Guid? ContentTypeId { get; set; }
        public Guid? ProgrammeGroupId { get; set; }
        public string? Origin {  get; set; }
        public ContentEpisode ContentEpisode { get; set; }
        public OTT OTT { get; set; }
        public ContentFilterProfile FilterProfile { get; set; }
        public string MaterialStatus { get; set; }
        public Guid Id { get; set; }

        public FilterModel ToFulltextFilterModel()
        {
            return new FilterModel
            {
                Prefix = Prefix,
                SearchText = SearchText,
                WholeWord = WholeWord
            };
        }
    }
}
