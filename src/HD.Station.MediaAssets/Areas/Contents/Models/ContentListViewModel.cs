using HD.Station.Data.MediaAssets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Contents.Models
{
    public class ContentListViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Code { get; set; }

        public long? Duration { get; set; }

        public int Status { get; set; }


        public Guid ProgrammeId { get; set; }

        public bool Archived { get; set; }


        public Guid Type { get; set; }

        public byte[] Revision { get; set; }

        public IEnumerable<Programme> ProgrammeView { get; set; }

        public string ProgrammeName { get; set; }
    }
}
