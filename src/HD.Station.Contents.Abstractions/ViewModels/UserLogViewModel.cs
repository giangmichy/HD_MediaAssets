using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents
{
    public class UserLogViewModel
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
        public string? DurationStr
        {
            get
            {
                if (Duration != null)
                {
                    var tc = new TimeCode();
                    tc.FromMiliSecond(Duration ?? 0);
                    return tc.ToHDString();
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
                    return tc.ToHDString();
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
                    return tc.ToHDString();
                }
                return null;
            }
            set { }
        }
       


        public UserLogViewModel()
        {

        }
    }
}
