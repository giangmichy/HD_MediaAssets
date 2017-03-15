using HD.Station.Data.MediaAssets;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Systems.Models.Contents
{
    public class ContentViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(256)]
        public string Name { get; set; }

        [StringLength(2048)]
        public string Description { get; set; }

        [StringLength(256)]
        public string Code { get; set; }

        public long Duration { get; set; }

        public int Status { get; set; }


        public Guid ProgrammeId { get; set; }

        public bool Archived { get; set; }


        public Guid Type { get; set; }

        [Timestamp]
        public byte[] Revision { get; set; }
        public IEnumerable<ContentGenre> ContentGenre { get; set; }

        public IEnumerable<Programme> ProgrammeView { get; set; }

        public string ProgrammeName { get; set; }

        public static ContentViewModel FromModel(Content Content, IEnumerable<Programme> Programme)
        {
            var obj = new ContentViewModel();
            if (Content != null)

            {
                obj
                   = new ContentViewModel
                   {
                       Id = Content.Id,
                       Name = Content.Name,
                       Description = Content.Description,
                       ProgrammeId = Content.ProgrammeId,
                       Code = Content.Code,
                       Duration = Content.Duration,
                       Revision = Content.Revision,
                       Archived = Content.Archived,
                       Type = Content.Type,
                       Status = Content.Status,
                       ProgrammeName = Content.Programme.Name,

                   };
            }

            //  IEnumerable<StorageLocation> storageLocation = null;

            obj.ProgrammeView = from action in Programme
                                      select new Programme
                                      {
                                          Name = action.Name,
                                          Id = action.Id
                                      };
            return obj;
        }

        public Content ToModel()
        {
            return new Content

            {
                Id = this.Id,
                Name = this.Name,
                Description = this.Description,
                ProgrammeId = this.ProgrammeId,
                Code = this.Code,
                Duration = this.Duration,
                Revision = this.Revision,
                Type = this.Type,
                Status = this.Status,
                Archived = this.Archived

            };
        }
    }
}
