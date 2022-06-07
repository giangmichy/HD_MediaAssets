using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HD.Station.Contents.Features.MAM.Contents.Models
{
	public class ContentEpisodeViewModel
	{
		public Guid Id { get; set; }
		public Guid? ContentSeriesId { get; set; }
		[Required]
		public int EpisodeNumber { get; set; }
		[Required]
		public int RunsCount { get; set; }
		public string TitleEN { get; set; }
		public string TitleVI { get; set; }
		public string SubtitleEN { get; set; }
		public string SubtitleVI { get; set; }
		public string SummaryEN { get; set; }
		public string SummaryVI { get; set; }
		public string ShortSummaryEN { get; set; }
		public string ShortSummaryVI { get; set; }
		public string Director { get; set; }
		public string Cast { get; set; }
     
	}
}
