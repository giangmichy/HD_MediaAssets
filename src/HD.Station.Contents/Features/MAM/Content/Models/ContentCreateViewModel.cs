using System;
using System.Collections.Generic;
using System.Text;
using HD.Station.Contents.Data;

namespace HD.Station.Contents.Models
{
    public class ContentCreateViewModel:Content
    {
        public Guid WorkflowId { get; set; }
        public Guid? ChannelId { get; set; }

        public Content ToModel()
        {
            return new Content
            {
                Name = Name,
                Code = Code,
                BroadcastDate = BroadcastDate,
                Archived = Archived,
                ContentTypeId = ContentTypeId,
                Description = Description,
                Duration = Duration,
                ProgrammeId = ProgrammeId,
                OUId = OUId,
                IsLive = IsLive,
                Status = Status,
                ContentSubjects = ContentSubjects,
                SerializedProperties = SerializedProperties,
            };
        }
    }
}
