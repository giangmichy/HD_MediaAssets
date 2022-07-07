using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Contents.Features.MAM.Contents.Models
{
    public class PreviewViewModel
    {
        public List<string> LstPreviewUrl { get; set; }
        public long? MarkIn { get; set; }
        public long? MarkOut { get; set; }
    }
}
