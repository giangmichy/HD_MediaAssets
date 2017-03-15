using HD.Station.Data.MediaAssets;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Systems.Models.ContentMetadataFields
{
    public class ContentMetadataFieldViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(256)]
        public string Name { get; set; }

        [StringLength(256)]
        public string Description { get; set; }

        [StringLength(256)]
        public string Label { get; set; }

        public Guid? ContentMetadataFieldTypeId { get; set; }

        public bool Disabled { get; set; }

        public string DefaultValue { get; set; }

        public string Mask { get; set; }

        public string Pattern { get; set; }

        public string ValueOptionSql { get; set; }

        public Guid? ContentMetadataTypeId { get; set; }

        public IEnumerable<ContentMetadataFieldType> ContentMetadataFieldTypeView { get; set; }
        public string FieldTypeName { get; set; }
        public IEnumerable<ContentMetadataType> ContentMetadataTypeView { get; set; }
        public string TypeName { get; set; }

        public static ContentMetadataFieldViewModel FromModel(ContentMetadataField ContentMetadataField, IEnumerable<ContentMetadataFieldType> ContentMetadataFieldType, IEnumerable<ContentMetadataType> ContentMetadataType)
        {
            var obj = new ContentMetadataFieldViewModel();
            if (ContentMetadataField != null)

            {
                obj
                   = new ContentMetadataFieldViewModel
                   {
                       Id = ContentMetadataField.Id,
                       Name = ContentMetadataField.Name,
                       Description = ContentMetadataField.Description,
                       Label = ContentMetadataField.Label,
                       Disabled = ContentMetadataField.Disabled,
                       ContentMetadataFieldTypeId = ContentMetadataField.ContentMetadataFieldTypeId,
                       ContentMetadataTypeId = ContentMetadataField.ContentMetadataTypeId,
                       Mask = ContentMetadataField.Mask,
                       Pattern = ContentMetadataField.Pattern,
                       DefaultValue = ContentMetadataField.DefaultValue,
                       ValueOptionSql = ContentMetadataField.ValueOptionSql,
                       TypeName = ContentMetadataField.ContentMetadataType.Name,
                       FieldTypeName = ContentMetadataField.ContentMetadataFieldType.Name


                   };
            }

            obj.ContentMetadataTypeView = from action in ContentMetadataType
                                          select new ContentMetadataType
                                          {
                                              Name = action.Name,
                                              Id = action.Id
                                          };

            obj.ContentMetadataFieldTypeView = from action in ContentMetadataFieldType
                                               select new ContentMetadataFieldType
                                               {
                                                   Name = action.Name,
                                                   Id = action.Id
                                               };
            return obj;
        }

        public ContentMetadataField ToModel()
        {
            return new ContentMetadataField
            {
                Id = this.Id,
                Name = this.Name,
                Description = this.Description,
                Label = this.Label,
                Disabled = this.Disabled,
                Mask = this.Mask,
                Pattern = this.Pattern,
                DefaultValue = this.DefaultValue,
                ContentMetadataTypeId = this.ContentMetadataTypeId,
                ContentMetadataFieldTypeId = this.ContentMetadataFieldTypeId,
                ValueOptionSql = this.ValueOptionSql
            };
        }
    }
}