using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.MediaAssets.Web.Features.MAM.Shared
{
    public class CodeViewModel
    {

        public Guid Id { get; set; }
        [Display(Name = "Code")]
        public int Code { get; set; }
        public string StringCode { get; set; }
    }
}
