using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Systems.Models.ContentMetadataProfiles
{
    public class ContentMetadataProfileDesignViewModel
    {
        public ContentMetadataProfileViewModel ContentMetadataProfile { get; set; }

        public object Design
        {
            get
            {
                if (ContentMetadataProfile != null && ContentMetadataProfile != null )
                {
                    return ContentMetadataProfile;
                }
                else
                {
                    return "{'shapes':[],'connections':[]}";
                }
            }
        }

        public string ContentMetadataProfileName
        {
            get
            {
                if (ContentMetadataProfile != null && ContentMetadataProfile.Name != null)
                {
                    return ContentMetadataProfile.Name;
                }
                else
                {
                    return "";
                }
            }
        }
    }
}
