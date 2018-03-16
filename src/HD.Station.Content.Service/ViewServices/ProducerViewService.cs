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
	[Service(ServiceType = typeof(IProducerViewService))]
	public class ProducerViewService : ViewService, IProducerViewService
	{
		private readonly IContentService _producerService;
		public ProducerViewService(IContentService producerService)
		{
			_producerService = producerService;
		}
		public override async Task<IEnumerable<SelectListItem>> GetSelectListItemAsync()
		{
			try
			{
				var producerSelectItems = await _producerService.GetAllProducersAsync()
					.OrderBy(c => c.Name)
					.Select(a => new SelectListItem()
					{
						Value = a.Id.ToString(),
						Text = a.Name
					}).ToListAsync();
				return producerSelectItems;

			}
			catch (Exception)
			{

				throw;
			}
		}
	}
}
