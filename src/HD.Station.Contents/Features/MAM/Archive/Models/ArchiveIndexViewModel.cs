using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Features.MAM.Models
{
    public class ArchiveIndexViewModel
    {
    }

    public enum ContentArchiveFilterDate
    {
        [Display(Name = "Month")]
        Month,
        [Display(Name = "3 weeks ago ")]
        ThreeWeeksAgo,
        [Display(Name = "1 month ago ")]
        OneMonthAgo,
        [Display(Name = "2 month ago ")]
        TwoMonthAgo,
        [Display(Name = "3 month ago ")]
        ThreeMonthAgo,
        [Display(Name = "4 month ago ")]
        FourMonthAgo,
        [Display(Name = "5 month ago ")]
        FiveMonthAgo,
        [Display(Name = "6 month ago ")]
        SixMonthAgo,
    }
}
