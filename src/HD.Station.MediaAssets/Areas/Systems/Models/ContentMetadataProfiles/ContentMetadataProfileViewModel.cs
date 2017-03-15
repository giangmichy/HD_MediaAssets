using HD.Station.Data.MediaAssets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Systems.Models.ContentMetadataProfiles
{
    public class ContentMetadataProfileViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public static ContentMetadataProfileViewModel FromModel(ContentMetadataProfile ContentMetadataProfile)
        {
            return new ContentMetadataProfileViewModel
            {
                Id = ContentMetadataProfile.Id,
                Name = ContentMetadataProfile.Name,
            };
        }

        public ContentMetadataProfile ToModel()
        {
            return new ContentMetadataProfile
            {
                Id = this.Id,
                Name = this.Name,
            };
        }
    }
}
