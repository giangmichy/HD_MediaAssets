using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using HD.Station.Reports.Aggregates;

namespace HD.Station.Contents.Reports.Models
{
    public class ContentItemViewModel : ReportItem
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string CreatedUser { get; set; }
        public string CreatedDate { get; set; }
        public int RunCount { get; set; }
        public string BroadcastDate { get; set; }
        public string Duration { get; set; }
        public string? Programme { get; set; }
        public string? Description { get; set; }

        public int OrderNumber { get; set; }

        //episode
        public int EpisodeNumber { get; set; }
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


        //asset

        public int CountAssetImage { get; set; }
        public int CountAssetRAW { get; set; }


        public ContentItemViewModel() { }

        public ContentItemViewModel(Content model)
        {
            if(model != null)
            {
                Code = model.Code;
                Name = model.Name;
                CreatedUser = model.CreatedUser;
                RunCount = model.RunCount;
                BroadcastDate = string.Format("{0:dd/MM/yyyy}", model.BroadcastDate);
                CreatedDate = string.Format("{0:dd/MM/yyyy}", model.CreatedDate);
                Programme = model.Programme?.Name;
                Description = model.Description;


                //episode
                EpisodeNumber = model.Episode?.EpisodeNumber ?? 0;
                TitleEN = model.Episode?.TitleEN;
                TitleVI = model.Episode?.TitleVI;
                SubtitleEN = model.Episode?.SubtitleEN;
                SubtitleVI = model.Episode?.SubtitleVI;
                SummaryEN = model.Episode?.SummaryEN;
                SummaryVI = model.Episode?.SummaryVI;
                ShortSummaryEN = model.Episode?.ShortSummaryEN;
                ShortSummaryVI = model.Episode?.ShortSummaryVI;
                Director = model.Episode?.Director;
                Cast = model.Episode?.Cast;
                ScriptWriter = model.Episode?.ScriptWriter;
                Camera = model.Episode?.Camera;
                YearProduction = model.Episode?.YearProduction;



            }
        }
    }
}
