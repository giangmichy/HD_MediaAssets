using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Integration
{
    public class HDMediaAssets : IMedia
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid? AssetTypeId { get; set; }
        public string TypeName { get; set; }
        public MediaStatus Status { get; set; }
        public ApprovalStatus ApprovalStatus { get; set; }
        public Rational Rational { get; set; }
        public long Offset { get; set; }
        public long Duration { get; set; }
        public long PackageSize { get; set; }
        public bool IsActive { get; set; }
    }
}
