using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class ContentViewModel
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string ProductName { get; set; }
        public string ProductModel { get; set; }
        public int BlockDuration { get; set; }
        public DateTime CreateTime { get; set; }
        public Guid TypeId { get; set; }
        public string TypeName { get; set; }
        public Guid? RegisterId { get; set; }
        public string RegisterName { get; set; }
        public Guid? ProducerId { get; set; }
        public string ProducerName { get; set; }
        public Guid AreaId { get; set; }
        public string AreaName { get; set; }
        public Guid? ProductGroupId { get; set; }
        public string ProductGroupName { get; set; }
        public int? Approve { get; set; }
        public string ApproveStr
        {
            get { return Approve == 0 ? "Not Approve" : (Approve == 1 ? "Approve" : "Approve Until"); }
        }
        public DateTime? ApproveEndDate { get; set; }
        public Guid? LastProductModel { get; set; }
        public string LastProductModelName { get; set; }
    }
}