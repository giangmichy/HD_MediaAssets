using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents
{
    public class ContentArchivePackageSizeModel
    {
        public Guid AssetTypeId { get; set; }
        public Guid ArchiveId { get; set; }
        public long PackageSize { get; set; }
    }
}
