using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.TVAD.Web.Models
{
    public class ContentDocumentViewModel
    {
        public Guid Id { get; set; }
        public Guid ContentId { get; set; }		
		public List<Guid> LstAssetId { get; set; }    
        public int Approve { get; set; }
        public string ApproveNote { get; set; }
    }
}