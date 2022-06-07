using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using HD.Station.ComponentModel.DataAnnotations;
using HD.Station.Contents.Data;
using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Data;
using HD.Station.MediaAssets.Models;

namespace HD.Station.Contents.Models
{
    public class ProgrammeGroupViewModel : ViewBase<ProgrammeGroup, Guid>
    {
        public ProgrammeGroupViewModel()
        {
        }

        public ProgrammeGroupViewModel(ProgrammeGroup model) : base(model)
        {
            Id = model.Id;
            Name = model.Name;
            Description = model.Description;
            Disabled = model.Disabled;
            CreatedUser = model.CreatedUser;
            CreatedDate = model.CreatedDate;
            LastModified = model.LastModified;
            LastModifiedUser = model.LastModifiedUser; 
        }

        [Hidden]
        public override Guid Id { get => base.Id; set => base.Id = value; }
        [GridDisplay]
        [Display]
        public string Name { get; set; }
        [GridDisplay]
        [Display]
        public string Description { get; set; }
        [GridDisplay]
        [Display]
        public bool Disabled { get; set; }
        [GridDisplay]
        [Display(Name = "Created User")]
        public string CreatedUser { get; set; }
        [GridDisplay]
        [Display(Name = "Created Date")]
        public DateTimeOffset CreatedDate { get; set; }
        [GridDisplay]
        [Display(Name = "Last Modified")]
        public DateTimeOffset? LastModified { get; set; }
        [GridDisplay]
        [Display(Name = "Last Modified User")]
        public string LastModifiedUser { get; set; }
        public override ProgrammeGroup ToModel()
        {
            throw new NotImplementedException();
        }
    }
}
