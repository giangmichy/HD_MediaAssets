using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HD.MAM.Web.ViewServices
{
	public interface IUserViewService : IViewService
	{
		Task<IEnumerable<SelectListItem>> GetFullNameListAsync();
		Task<IEnumerable<SelectListItem>> GetEmailListAsync();
	}
}
