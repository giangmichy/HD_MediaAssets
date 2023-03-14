using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.Station.Contents.Data;
using HD.Station.WebComponents.Upload;

namespace HD.Station.Contents.Features.MAM.Contents.Models
{
    public class ContentDetailViewModel
    {
        public Guid Id { get; set; }
        public Data.Content Content { get; set; }
        public IEnumerable<UploadType> UploadTypes { get; set; } = new List<UploadType>();
        public IEnumerable<UploadType> IngestTypes { get; set; } = new List<UploadType>();
        public bool Uploadable => UploadTypes?.Any() ?? false;
        public bool Ingestable => IngestTypes?.Any() ?? false;
        public Guid? ContentTypeId { get; set; }
        public Guid? ProgrammeId { get; set; }
        public string? SerializedProperties { get; set; }
        public List<Guid>? Subjects { get; set; }
  


    }
}
