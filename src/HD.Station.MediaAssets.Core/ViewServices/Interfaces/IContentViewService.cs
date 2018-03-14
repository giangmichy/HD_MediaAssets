using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HD.Station.MediaAssets.ViewServices
{
	public interface IContentViewService : IViewService
	{
		Task<IEnumerable<SelectListItem>> GetAssetCodeListAsync();
		Task<IEnumerable<SelectListItem>> GetProductNameListAsync();
	}
}
