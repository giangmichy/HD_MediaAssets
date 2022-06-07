using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Contents.Dashboard.ViewComponents.Models
{
    public class AssetDownnloadReportModel
    {
        public int DownloadedQuantityByDay { get; set; }
        public int DownloadedQuantityByWeek { get; set; }
        public int UploadedQuantityByDay { get; set; }
        public int UploadedQuantityByWeek { get; set; }
        public int DownloadedQuantityOfChannelByDay { get; set; }
        public int DownloadedQuantityOfChannelByWeek { get; set; }
        public int UploadedQuantityOfChannelByDay { get; set; }
        public int UploadedQuantityOfChannelByWeek { get; set; }
    }
}
