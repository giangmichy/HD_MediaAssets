using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web
{
    public class AppSettings
    {
        public string ReportHost { get; set; }
    }

    public class Settings
    {
        public AppSettings AppSettings { get; set; }
    }
}
