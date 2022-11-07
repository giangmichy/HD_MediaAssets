using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Features.MAM.Models
{
    public class ContentArchiveFilterModel
    {

        public string? SearchText { get; set; } // from AssetFilter
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Guid[] ProgrammeIds { get; set; }
        public Guid TemplateId { get; set; }

        public ContentArchiveFilterProfile FilterProfile { get; set; }
    }

    public enum ContentArchiveFilterProfile
    {
        [Display(Name = "All contents")]
        None = 0,
        [Display(Name = "Contents have files")]
        HasFiles = 1,
        [Display(Name = "Contents has been archived")]
        Archived = 2,
        [Display(Name = "Contents is not archived")]
        NotArchived = 2,
    }
}
