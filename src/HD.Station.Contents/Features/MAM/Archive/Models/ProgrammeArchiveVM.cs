using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Features.MAM.Models
{
    public class ProgrammeArchiveVM
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public long LocationPackageSize { get; set; }
        public long TapePackageSize { get; set; }
        public string? StorageStatus { get; set; }
        public string? ArchiveStatus { get; set; }
    }
}
