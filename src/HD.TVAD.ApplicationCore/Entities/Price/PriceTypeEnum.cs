using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HD.MediaAssets.ApplicationCore.Entities.Price
{
    public enum PriceTypeEnum
    {
        [Display(Name = "Free")]
        Free = 0,
        [Display(Name = "Ceiling")]
        Ceiling = 1,
        [Display(Name = "Rate")]
        Rate = 2,
        [Display(Name = "Rate by one block")]
        RateByBlock = 3,
        [Display(Name = "Retail")]
        Retail = 4
    }
}
