using HD.Station.Data.MediaAssets;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;


namespace HD.Station.Areas.Systems.Models.MAM
{
    public class ValueFieldViewModel
    {
        public Guid Id { get; set; }
        public string Value { get; set; }
        public string ContentName { get; set; }
        public int Duration { get; set; }
        public byte[] Revision { get; set; }
        public string FieldName { get; set; }
        public string HtmlTag { get; set; }
    }
}
