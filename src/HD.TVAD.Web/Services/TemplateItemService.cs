using System;
using System.Collections.Generic;
using System.Text;
using HD.MediaAssets.ApplicationCore.Entities;
using HD.MediaAssets.ApplicationCore.Repositories;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.Station;

namespace HD.MediaAssets.Web.Services
{
	[Service(ServiceType = typeof(ITemplateItemService))]
	public class TemplateItemService : Service<TemplateItem, ITemplateItemRepository>, ITemplateItemService
	{
		public TemplateItemService(ITemplateItemRepository repository) : base(repository)
		{

		}
	}
}
