using HD.Station.Data.MediaAssets;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Systems.Models.StorageLocations
{
    public class StorageLocationViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(256)]
        public string Name { get; set; }

        [StringLength(2048)]
        public string Description { get; set; }

        public string Path { get; set; }
        public string UncPath { get; set; }
        public Data.StorageType StorageType { get; set; }
        //public string StorageTypeDescription { get; set; }
       // public IEnumerable<SelectListItem> StorageTypeView { get; set; }
        //public string StorageTypeDescription { get; set; }

        public static StorageLocationViewModel FromModel(StorageLocation StorageLocation)
        {
            var obj = new StorageLocationViewModel
            {
                Id = StorageLocation.Id,
                Name = StorageLocation.Name,
                Description = StorageLocation.Description,
                Path = StorageLocation.Path,
                UncPath = StorageLocation.UncPath,
                StorageType = StorageLocation.StorageType,
               // StorageTypeDescription = ((Data.StorageType)StorageLocation.StorageType).ToString()
            };

          /*  IEnumerable<Data.StorageType> storageTypes = Enum.GetValues(typeof(Data.StorageType)).Cast<Data.StorageType>();
            obj.StorageTypeView = from action in storageTypes
                                  select new SelectListItem
                                  {
                                      Text = action.ToString(),
                                      Value = ((int)action).ToString()
                                  };*/
            return obj;
        }

        public StorageLocation ToModel()
        {
            return new StorageLocation
            {
                Id = this.Id,
                Name = this.Name,
                Description = this.Description,
                Path = this.Path,
                UncPath = this.UncPath,
                StorageType = this.StorageType,
                //StorageTypeDescription = this.StorageTypeDescription
            };
        }
    }
}