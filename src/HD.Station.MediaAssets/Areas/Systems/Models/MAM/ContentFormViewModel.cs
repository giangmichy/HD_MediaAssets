using HD.Station.Data.MediaAssets;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Contents.Models.MAM
{
    public class ContentFormViewModel
    {
        public Guid Id { get; set; }
        public string ContentDetail { get; set; }
    }
}
