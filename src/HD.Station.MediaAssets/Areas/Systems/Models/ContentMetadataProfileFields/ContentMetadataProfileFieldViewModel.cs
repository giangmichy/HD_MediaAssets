using HD.Station.Data.MediaAssets;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Systems.Models.ContentMetadataProfileFields
{
    public class ContentMetadataProfileFieldViewModel
    {
        public Guid Id { get; set; }

        public Guid ContentMetadataProfileId { get; set; }
        public Guid ContentMetadataFieldId { get; set; }
        public int OrderNumber { get; set; }
        public bool Visible { get; set; }
        public bool Enable { get; set; }
        public bool Searchable { get; set; }
        public bool Sortable { get; set; }
        public IEnumerable<ContentMetadataProfile> ContentMetadataProfileView { get; set; }
        public string ProfileName { get; set; }
        public IEnumerable<ContentMetadataField> ContentMetadataFieldView { get; set; }
        public string FieldName { get; set; }


        public static ContentMetadataProfileFieldViewModel FromModel(ContentMetadataProfileField ContentMetadataProfileField, IEnumerable<ContentMetadataProfile> ContentMetadataProfile, IEnumerable<ContentMetadataField> ContentMetadataField)
        {
            var obj =new ContentMetadataProfileFieldViewModel();
            if (ContentMetadataProfileField != null)
            
            {
                obj
                   = new ContentMetadataProfileFieldViewModel
                   {
                       Id = ContentMetadataProfileField.Id,
                       OrderNumber = ContentMetadataProfileField.OrderNumber,
                       Visible = ContentMetadataProfileField.Visible,
                       Enable = ContentMetadataProfileField.Enable,
                       Sortable = ContentMetadataProfileField.Sortable,
                       Searchable = ContentMetadataProfileField.Searchable,
                       ContentMetadataProfileId = ContentMetadataProfileField.ContentMetadataProfileId,
                       ProfileName = ContentMetadataProfileField.ContentMetadataProfile.Name,
                        ContentMetadataFieldId = ContentMetadataProfileField.ContentMetadataFieldId,
                       FieldName = ContentMetadataProfileField.ContentMetadataField.Name
                   };
            }
            
            
            obj.ContentMetadataProfileView = from action in ContentMetadataProfile
                                      select new ContentMetadataProfile
                                      {
                                      Name = action.Name,
                                      Id = action.Id
                                  };

            obj.ContentMetadataFieldView = from action in ContentMetadataField
                                             select new ContentMetadataField
                                             {
                                                 Name = action.Name,
                                                 Id = action.Id
                                             };
            return obj;
        }

        public ContentMetadataProfileField ToModel()
        {
            return new ContentMetadataProfileField
            {
                Id = this.Id,
                OrderNumber = this.OrderNumber,
                Visible = this.Visible,
                Enable = this.Enable,
                Searchable = this.Searchable,
                Sortable = this.Sortable,
                ContentMetadataFieldId = this.ContentMetadataFieldId,
                ContentMetadataProfileId = this.ContentMetadataProfileId
            };
        }
    }
}