using HD.Station.Data.MediaAssets;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Contents.Models.Contents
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

        public IEnumerable<Programme> ProgrammeView { get; set; }
        public IEnumerable<Genre> Genre { get; set; }
        public IEnumerable<Guid> GenreIds { get; set; }
        public IEnumerable<Subject> Subject { get; set; }
        public IEnumerable<Guid> SubjectIds { get; set; }
        public IEnumerable<TargetAudience> TargetAudience { get; set; }
        public IEnumerable<Guid> TargetAudienceIds { get; set; }
        public string TargetAudieceName { get; set; }

        public string ProgrammeName { get; set; }

        public static ContentViewModel FromModel(Content content, 
            IEnumerable<Programme> programme,
            IEnumerable<Genre> genre,
            IEnumerable<Subject> subject,
            IEnumerable<TargetAudience> targetAudience)
        {
            var obj = new ContentViewModel();
            if (content != null)

            {
                obj
                   = new ContentViewModel
                   {
                       Id = content.Id,
                       Name = content.Name,
                       Description = content.Description,
                       ProgrammeId = content.ProgrammeId,
                       Code = content.Code,
                       Duration = content.Duration,
                       Revision = content.Revision,
                       Archived = content.Archived,
                       Type = content.Type,
                       Status = content.Status,
                       ProgrammeName = content.Programme.Name,
                       GenreIds = (from c in content.ContentGenre
                                   select new Guid(c.GenreId.ToString())).AsEnumerable(),
                       SubjectIds = (from d in content.ContentSubject
                                     select new Guid(d.SubjectId.ToString())).AsEnumerable(),
                       TargetAudienceIds =( from a in content.ContentTargetAudience
                                  select new Guid(a.TargetAudienceId.ToString())).AsEnumerable(),                       
                   };
            }

            obj.Genre = from action in genre
                        select new Genre
                        {
                            Name = action.Name,
                            Id = action.Id
                        };

            obj.ProgrammeView = from action in programme
                                select new Programme
                                {
                                    Name = action.Name,
                                    Id = action.Id
                                };

            obj.Subject = from action in subject
                          select new Subject
                          {
                              Name = action.Name,
                              Id = action.Id
                          };
            obj.TargetAudience = from action in targetAudience
                                 select new TargetAudience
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
                Archived = this.Archived,
            };
        }
    }
}

