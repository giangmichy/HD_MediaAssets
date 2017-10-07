using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class ContentMetadataTypeViewModel
    {        
        public Guid? Id { get; set; }       
        public string Name { get; set; }        
        public string Description { get; set; }
        public string HtmlTag { get; set; }        
    }
}