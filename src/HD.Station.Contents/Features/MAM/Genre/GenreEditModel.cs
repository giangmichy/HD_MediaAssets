using System;
using System.Collections.Generic;
using System.Text;
using HD.Station.Contents.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HD.Station.Contents.Models
{
    public class GenreEditModel : Genre
    {
        public bool HasChild { get; set; }
        public List<SelectListItem>? ParentOptions { get; set; }
        public string DurationStr
        {
            get
            {
                var tc = new TimeCode();
                tc.FromMiliSecond(Duration);
                return tc.ToHDString();
            }
            set { }
        }
    }
}
