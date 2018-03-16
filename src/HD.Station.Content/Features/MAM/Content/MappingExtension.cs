using HD.Station.Content.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using HD.Station.Content.Core.Data;
using HD.Station.Content.Features.MAM.Shared;

namespace HD.Station.Content.Features.MAM.Contents
{
    public static class MappingExtension
    {
        public static ContentViewModel ToViewModel(this Core.Data.Content asset)
        {
            return new ContentViewModel()
            {
                Id = asset.Id,
                Code = asset.Code,
                ProducerId = asset.ProducerId,
                ProducerName = asset.ProducerId.HasValue ? asset.ProducerName : "",
                ProductName = asset.ProductName,
                ProductModel = asset.ProductModel,
                BlockDuration = asset.BlockDuration,
                CreateTime = asset.CreateTime,
                TypeId = asset.TypeId,
                TypeName = asset.TypeName,
                RegisterId = asset.RegisterId,
                RegisterName = asset.RegisterId.HasValue ? asset.RegisterName : "",
                ProductGroupId = asset.ProductGroupId,
                ProductGroupName = asset.ProductGroupId.HasValue ? asset.ProductGroupName : "",
                Approve = asset.Approve,
                ApproveEndDate = asset.ApproveEndDate,
                LastProductModel = asset.LastProductModel,
                LastProductModelName = asset.LastProductModel.HasValue ? asset.LastProductModelName : "",
                Text = asset.Text,
                EndDate = asset.EndDate
            };
        }
        public static IEnumerable<ContentViewModel> ToViewModel(this IQueryable<Core.Data.Content> items)
        {
            foreach (var item in items)
            {
                yield return item.ToViewModel();
            }
        }

		public static IQueryable<ContentViewModel> ToIQueryableViewModel(this IQueryable<Core.Data.Content> items)
		{
			return items.Select( asset => new ContentViewModel()
			{
				Id = asset.Id,
				Code = asset.Code,
				ProducerId = asset.ProducerId,
				ProducerName = asset.ProducerId.HasValue? asset.ProducerName : "",
				ProductName = asset.ProductName,
				ProductModel = asset.ProductModel,
				BlockDuration = asset.BlockDuration,
				CreateTime = asset.CreateTime,
				TypeId = asset.TypeId,
				TypeName = asset.TypeName,
				RegisterId = asset.RegisterId,
				RegisterName = asset.RegisterId.HasValue ? asset.RegisterName : "",
				ProductGroupId = asset.ProductGroupId,
				ProductGroupName = asset.ProductGroupId.HasValue ? asset.ProductGroupName : "",
				Approve = asset.Approve,
				ApproveEndDate = asset.ApproveEndDate,
				LastProductModel = asset.LastProductModel,
				LastProductModelName = asset.LastProductModel.HasValue ? asset.LastProductModelName : "",
				Text = asset.Text,
                EndDate = asset.EndDate
			});
		}
		public static DeleteViewModel ToDeleteViewModel(this Core.Data.Content item)
        {
            return new DeleteViewModel()
            {
                Id = item.Id,
            };
        }
        public static Core.Data.Content ToDataModel(this ContentCreateViewModel viewModel)
        {
            return new Core.Data.Content()
            {
                Id = Guid.NewGuid(),
            };
        }        
    }
}
