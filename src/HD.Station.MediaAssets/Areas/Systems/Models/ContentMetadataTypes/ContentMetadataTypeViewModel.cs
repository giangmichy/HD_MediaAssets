using HD.Station.Data.MediaAssets;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Systems.Models.ContentMetadataTypes
{
    public class ContentMetadataTypeViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(256)]
        public string Name { get; set; }

        [StringLength(256)]
        public string Description { get; set; }


        public static ContentMetadataTypeViewModel FromModel(ContentMetadataType ContentMetadataType)
        {
            return new ContentMetadataTypeViewModel
            {
                Id = ContentMetadataType.Id,
                Name = ContentMetadataType.Name,
                Description =ContentMetadataType.Description,

            };
        }

        public ContentMetadataType ToModel()
        {
            return new ContentMetadataType
            {
                Id = this.Id,
                Name = this.Name,
                Description = this.Description
            };
        }
    }
    
}