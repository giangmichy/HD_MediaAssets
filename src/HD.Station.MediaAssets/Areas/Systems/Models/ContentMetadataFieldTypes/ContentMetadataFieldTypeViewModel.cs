using HD.Station.Data.MediaAssets;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Systems.Models.ContentMetadataFieldTypes
{
    public class ContentMetadataFieldTypeViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(256)]
        public string Name { get; set; }

        [StringLength(256)]
        public string Description { get; set; }

        public string HtmlTag { get; set; }


        public static ContentMetadataFieldTypeViewModel FromModel(ContentMetadataFieldType ContentMetadataFieldType)
        {
            return new ContentMetadataFieldTypeViewModel
            {
                Id = ContentMetadataFieldType.Id,
                Name = ContentMetadataFieldType.Name,
                Description =ContentMetadataFieldType.Description,
                HtmlTag = ContentMetadataFieldType.HtmlTag

            };
        }

        public ContentMetadataFieldType ToModel()
        {
            return new ContentMetadataFieldType
            {
                Id = this.Id,
                Name = this.Name,
                Description = this.Description,
                HtmlTag = this.HtmlTag
            };
        }
    }
    
}