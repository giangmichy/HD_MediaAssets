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
	[Service(ServiceType = typeof(IContentTypeViewService))]
	public class ContentTypeViewService : ViewService, IContentTypeViewService
	{
		private readonly IContentService _contentTypeService;
		public ContentTypeViewService(IContentService contentTypeService
			)
		{
			_contentTypeService = contentTypeService;			
		}

		public override async Task<IEnumerable<SelectListItem>> GetSelectListItemAsync()
		{
			try
			{
				var contentTypeSelectItems = await _contentTypeService.GetAllContentTypesAsync()
					.OrderBy(c => c.Name)
					.Select(a => new SelectListItem()
					{
						Value = a.Id.ToString(),
						Text = a.Name
					}).ToListAsync();
				return contentTypeSelectItems;

			}
			catch (Exception)
			{

				throw;
			}
		}
	}
}
