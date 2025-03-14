using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using HD.Station.Contents.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HD.Station.Contents.Models
{
    public class AgencyEditViewModel
    {
        public Guid Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string? Url { get; set; }
        public string? Logo { get; set; }
        public string? LogoPublished { get; set; }
        public string? Logo1 { get; set; }
        public string? Logo2 { get; set; }
        public string? Description { get; set; }
        public bool Disabled { get; set; }
        public Guid? JobTemplateId { get; set; }

        public AgencyEditViewModel()
        {

        }


        public AgencyEditViewModel(Agency model)
        {
            if (model != null)
            {
               Id = model.Id;
                Name = model.Name;
                Description = model.Description;
                Url = model.Url;
                Logo = model.Logo;
                LogoPublished = model.LogoPublished;
                Logo1 = model.Logo1;
                Logo2 = model.Logo2;
                JobTemplateId = model.JobTemplateId;
            }
        }

        public Agency ToModel()
        {
            var model = new Agency
            {
                Id = Id,
                Name = Name,
                Description = Description,
                Url = Url,
                Logo = Logo,
                LogoPublished = LogoPublished,
                Logo1 = Logo1,
                Logo2 = Logo2,
                Disabled = Disabled,
                JobTemplateId = JobTemplateId,
        };
            
            return model;
        }
    }
}
