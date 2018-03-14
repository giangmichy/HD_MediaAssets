using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HD.Station.MediaAssets.ViewServices
{
	public interface IUserViewService : IViewService
	{
		Task<IEnumerable<SelectListItem>> GetFullNameListAsync();
		Task<IEnumerable<SelectListItem>> GetEmailListAsync();
	}
}
