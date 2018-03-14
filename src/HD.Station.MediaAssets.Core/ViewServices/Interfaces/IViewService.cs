using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HD.Station.MediaAssets.ViewServices
{
	public interface IViewService
	{
		Task<IEnumerable<SelectListItem>> GetSelectListItemAsync();
		Task<IEnumerable<SelectListItem>> GetNameListAsync();
	}
}
