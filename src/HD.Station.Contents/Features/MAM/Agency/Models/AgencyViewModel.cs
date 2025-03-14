using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using HD.Station.ComponentModel.DataAnnotations;
using HD.Station.Contents.Data;

namespace HD.Station.Contents.Models
{
    public class AgencyViewModel
    {
        [GridDisplay(Width = 70)]
        [Display]
        public string? Logo { get; set; }
        public Guid Id { get; set; }
        [GridDisplay]
        [Display]
        public string Name { get; set; }
        [GridDisplay]
        [Display]
        public string? Description { get; set; }
        [GridDisplay]
        [Display]
        public string? Url { get; set; }
      
        [GridDisplay]
        [Display]
        public bool Disabled { get; set; }
        [GridDisplay(Width = 70)]
        [Display]
        public string? LogoPublished { get; set; }
        [GridDisplay(Width = 70)]
        [Display]
        public string? Logo1 { get; set; }
        [GridDisplay(Width = 70)]
        [Display]
        public string? Logo2 { get; set; }
        public Guid? JobTemplateId { get; set; }

        public AgencyViewModel()
        {

        }


        public AgencyViewModel(Agency model)
        {
            if(model != null)
            {
                Id = model.Id;
                Name = model.Name;
                Description = model.Description;
                Url = model.Url;
                Logo = model.Logo ?? string.Empty;
                Disabled = model.Disabled;
                LogoPublished = model.LogoPublished;
                Logo1 = model.Logo1 ?? string.Empty;
                Logo2 = model.Logo2 ?? string.Empty;
            }
        }
    }
}
