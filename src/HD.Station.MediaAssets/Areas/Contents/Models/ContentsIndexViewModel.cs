using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Contents.Models.Contents
{
    public class ContentsIndexViewModel
    {
        public string Filter { get; set; }
        public bool IncludeArchived { get; set; }
    }
}