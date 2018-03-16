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
	[Service(ServiceType = typeof(IRegisterViewService))]
	public class RegisterViewService : ViewService, IRegisterViewService
	{
		private readonly IContentService _registerService;
		public RegisterViewService(IContentService registerService)
		{
			_registerService = registerService;
		}
		public override async Task<IEnumerable<SelectListItem>> GetSelectListItemAsync()
		{
			try
			{
				var registerSelectItems = await _registerService.GetAllRegistersAsync()
					.OrderBy(c => c.Name)
					.Select(a => new SelectListItem()
					{
						Value = a.Id.ToString(),
						Text = a.Name
					}).ToListAsync();
				return registerSelectItems;

			}
			catch (Exception)
			{

				throw;
			}
		}
	}
}
