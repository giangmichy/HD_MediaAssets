using HD.Station.Data.MediaAssets;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Systems.Models.AssetTypes
{
    public class AssetTypeViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(256)]
        public string Name { get; set; }

        [StringLength(2048)]
        public string Description { get; set; }

        public Guid? StorageLocationId { get; set; }
        public string DefaultPath { get; set; }
        public IEnumerable<StorageLocation> StorageLocationView { get; set; }
        public string StorageLocationName { get; set; }
        

        public static AssetTypeViewModel FromModel(AssetType AssetType, IEnumerable<StorageLocation> StorageLocation)
        {
           
            var obj =new  AssetTypeViewModel();
            if (AssetType != null)
            
            {
                obj
                   = new AssetTypeViewModel
                   {
                       Id = AssetType.Id,
                       Name = AssetType.Name,
                       Description = AssetType.Description,
                       StorageLocationId = AssetType.StorageLocationId,
                       DefaultPath = AssetType.DefaultPath,
                       StorageLocationName = AssetType.StorageLocation.Name

                   };
            }
            
            //  IEnumerable<StorageLocation> storageLocation = null;
            
            obj.StorageLocationView = from action in StorageLocation
                                      select new StorageLocation
                                  {
                                      Name = action.Name,
                                      Id = action.Id
                                  };
            return obj;
        }

        public AssetType ToModel()
        {
            return new AssetType
            {
                Id = this.Id,
                Name = this.Name,
                Description = this.Description,
                StorageLocationId = this.StorageLocationId,
                DefaultPath = this.DefaultPath
            };
        }
    }
}