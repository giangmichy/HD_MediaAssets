using HD.Station;
using HD.Station.Content.Services;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Content.ViewServices
{
	[Service(ServiceType = typeof(IProductGroupViewService))]
	public class ProductGroupViewService : ViewService, IProductGroupViewService
	{
		private readonly IContentService _productGroupService;
		public ProductGroupViewService(IContentService productGroupService)
		{
			_productGroupService = productGroupService;
		}
		public override async Task<IEnumerable<SelectListItem>> GetSelectListItemAsync()
		{
			try
			{
				var productGroupSelectItems = await _productGroupService.GetAllProductGroupsAsync()
					.OrderBy(c => c.Name)
					.Select(a => new SelectListItem()
					{
						Value = a.Id.ToString(),
						Text = a.Name
					}).ToListAsync();
				return productGroupSelectItems;

			}
			catch (Exception)
			{

				throw;
			}
		}
	}
}
