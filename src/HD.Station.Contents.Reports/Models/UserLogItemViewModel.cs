using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Reports.Aggregates;

namespace HD.Station.Contents.Reports.Models
{
    public class UserLogItemViewModel : ReportItem
    {
        public string ContentName { get; set; }
        public string ProgrammeName { get; set; }
        public DateTimeOffset Date { get; set; }
        public long? Duration { get; set; }
        public long? FileSize { get; set; }
        public long? MarkIn { get; set; }
        public long? MarkOut { get; set; }
        public string User { get; set; }
        public Guid? AssetId { get; set; }
        public Guid? ContentId { get; set; }
        public string DateStr => Date.ToString("dd/MM/yyyy HH:mm:ss");
        public string FileSizeStr => Utils.ConvertFileSizeToString(FileSize ?? 0);
        public int OrderNumber { get; set; }
        public string? DurationStr
        {
            get
            {
                if (Duration != null)
                {
                    var tc = new TimeCode();
                    tc.FromMiliSecond(Duration ?? 0);
                    return tc.ToClockString();
                }
                return null;
            }
            set { }
        }

        public string? MarkInStr
        {
            get
            {
                if (MarkIn != null)
                {
                    var tc = new TimeCode();
                    tc.FromMiliSecond(MarkIn ?? 0);
                    return tc.ToClockString();
                }
                return null;
            }
            set { }
        }

        public string? MarkOutStr
        {
            get
            {
                if (MarkOut != null)
                {
                    var tc = new TimeCode();
                    tc.FromMiliSecond(MarkOut ?? 0);
                    return tc.ToClockString();
                }
                return null;
            }
            set { }
        }
        public UserLogItemViewModel(UserLogViewModel model)
        {
            if (model != null)
            {
                ContentName = model.ContentName;
                ProgrammeName = model.ProgrammeName;
                Date = model.Date;
                Duration = model.Duration;
                FileSize = model.FileSize;
                MarkIn = model.MarkIn;
                MarkOut = model.MarkOut;
                User = model.User;
                AssetId = model.AssetId;
                ContentId = model.ContentId;
            }
        }
    }
}

