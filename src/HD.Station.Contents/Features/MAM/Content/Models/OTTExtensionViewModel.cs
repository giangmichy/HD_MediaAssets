using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;
using HD.Data;
using HD.Station.Contents.Data;

namespace HD.Station.Contents.Models
{
	public class OTTExtensionViewModel: IIdentifiable<Guid>
    {
		//OTT
		public Guid Id { get; set; }
        public OTT OTT { get; set; }
        public ContentEpisode ContentEpisode { get; set; }
		//public DateTimeOffset? StartDate { get; set; }
		//public DateTimeOffset? EndDate { get; set; }
		//[Required]
		//public int RunsCount { get; set; }
		//[Required]
		//public bool Enabled { get; set; }

		//Episode
		//public Guid? ContentSeriesId { get; set; }
		//[Required]
		//public int EpisodeNumber { get; set; }
		//public string TitleEN { get; set; }
		//public string TitleVI { get; set; }
		//public string SubtitleEN { get; set; }
		//public string SubtitleVI { get; set; }
		//public string SummaryEN { get; set; }
		//public string SummaryVI { get; set; }
		//public string ShortSummaryEN { get; set; }
		//public string ShortSummaryVI { get; set; }
		//public string Director { get; set; }
		//public string Cast { get; set; }
		//public string ScriptWriter { get; set; }
  //      public string Camera { get; set; }
  //      public int? YearProduction { get; set; }
	}
}
