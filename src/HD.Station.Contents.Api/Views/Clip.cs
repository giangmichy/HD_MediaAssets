using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Contents.Api.Views {
    public class Clip {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string ProgrammeName { get; set; }
        public DateTimeOffset BroadcastDate { get; set; }
        public int QualityApproved { get; set; }
        public string QualityApprovedComment { get; set; }
        public string FileName { get; set; }
        public long PackageSize { get; set; }
        public Guid AssetId { get; set; }
        public int Framerate_Numerator { get; set; }
        public int Framerate_Demoniator { get; set; }
        public long TimeCode { get; set; }
        public long Duration { get; set; }
        public long MarkIn { get; set; }
        public long MarkOut { get; set; }
        public Guid WorkflowId { get; set; }

        public string TimeCodeStr {
            get {
                return GetTimeCodeStr(TimeCode);
            }
        }

        public string DurationStr {
            get {
                return GetTimeCodeStr(Duration);
            }
        }

        public string MarkInStr {
            get {
                return GetTimeCodeStr(MarkIn);
            }
        }
        public string MarkOutStr {
            get {
                return GetTimeCodeStr(MarkOut);
            }
        }

        public string GetTimeCodeStr(long val) {
            int fh = 3600 * 1000;//Framerate_Numerator / Framerate_Demoniator;
            int fm = 60 * 1000;//Framerate_Numerator / Framerate_Demoniator;
            int fs = 1000;///(Framerate_Numerator / Framerate_Demoniator);
            int h = (int)(val / fh);
            int m = (int)((val - fh * h) / fm);
            int s = (int)((val - fh * h - fm * m) / fs);
            int f = (int)((val - fh * h - fm * m - s * fs) / 25);//Framerate_Demoniator / (1000 * Framerate_Numerator));
            return string.Format("{0:00}:{1:00}:{2:00}:{3:00}", h, m, s, f);

        }
        public long GetFrameFromTimeCodeStr(string tcStr) {
            Utils.TimeCode tc = (Utils.TimeCode)tcStr;
            long frames = tc.Hour * 3600 * Framerate_Numerator / Framerate_Demoniator +
                tc.Minute * 60 * Framerate_Numerator / Framerate_Demoniator +
                tc.Second * Framerate_Numerator / Framerate_Demoniator / Framerate_Numerator +
                tc.Frame;
            return frames;
        }

        public long GetDurationInSec() {
            if (Framerate_Numerator == 0)
                return 0;
            //  return (long)(Duration * ((double)Framerate_Demoniator / (double)Framerate_Numerator));
            return Duration / 1000;
        }

        //public string UNCPath { get; set; }
        //public string StorageUserName { get; set; }
        //public string StoragePassword { get; set; }
        //public int QualityCheckStatus { get; set; }
        //public int ContentCheckStatus { get; set; }
    }
}
