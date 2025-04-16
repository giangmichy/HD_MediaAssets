using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.Station.Upload.Abstractions;

namespace HD.Station.Contents.Features.MAM.Contents.Models
{
    public class ContentDetailViewModel
    {
        public Guid Id { get; set; }
        public Data.Content Content { get; set; }
        public IEnumerable<IUploadType> UploadTypes { get; set; } = new List<IUploadType>();
        public IEnumerable<IUploadType> IngestTypes { get; set; } = new List<IUploadType>();
        public bool Uploadable => UploadTypes?.Any() ?? false;
        public bool Ingestable => IngestTypes?.Any() ?? false;
        public Guid? ContentTypeId { get; set; }
        public Guid? ProgrammeId { get; set; }
        public string? SerializedProperties { get; set; }
        public List<Guid>? Subjects { get; set; }
  


    }
}
