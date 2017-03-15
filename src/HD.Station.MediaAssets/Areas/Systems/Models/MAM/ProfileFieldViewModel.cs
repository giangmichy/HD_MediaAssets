using HD.Station.Data.MediaAssets;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Contents.Models.MAM
{
    public class ProfileFieldViewModel
    {
        public Guid Id { get; set; }

        public int OrderNumber { get; set; }
        public bool Visible { get; set; }
        public bool Enable { get; set; }
        public bool Searchable { get; set; }
        public bool Sortable { get; set; }
        public string ProfileName { get; set; }
        public string FieldName { get; set; }
        public string FieldLable { get; set; }
        public string HtmlTag { get; set; }
        public string Value { get; set; }

    }
}
