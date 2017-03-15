using HD.Station.Data.MediaAssets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Systems.Models.ContentMetadataFields
{
    public class ContentMetadataValueViewModel
    {
        public Guid Id { get; set; }
        public Guid? ContentMetadataFieldId { get; set; }
        public string Value { get; set; }
        public IEnumerable<ContentMetadataField> ContentMetadataFieldView { get; set; }
        public string FieldName { get; set; }
        public static ContentMetadataValueViewModel FromModel(ContentMetadataValue ContentMetadataValue, IEnumerable<ContentMetadataField> ContentMetadataField)

        {
            var obj = new ContentMetadataValueViewModel();
            if (ContentMetadataValue != null)

            {
                obj = new ContentMetadataValueViewModel
                {
                    Id = ContentMetadataValue.Id,
                    ContentMetadataFieldId = ContentMetadataValue.ContentMetadataFieldId,
                    Value = ContentMetadataValue.Value,
                    FieldName = ContentMetadataValue.ContentMetadataField.Name
                };
            }
            obj.ContentMetadataFieldView = from action in ContentMetadataField
                                           select new ContentMetadataField
                                           {
                                               Name = action.Name,
                                               Id = action.Id
                                           };

            return obj;
        }
        public ContentMetadataValue ToModel()
        {
            return new ContentMetadataValue
            {
                Id = this.Id,
                ContentMetadataFieldId = this.ContentMetadataFieldId,
                Value = this.Value

            };

        }
    }
}

