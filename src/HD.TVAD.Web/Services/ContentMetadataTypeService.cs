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
	[Service(ServiceType = typeof(IContentMetadataTypeService))]
	public class ContentMetadataTypeService : Service<ContentMetadataType, IContentMetadataTypeRepository>, IContentMetadataTypeService
    {
		public ContentMetadataTypeService(IContentMetadataTypeRepository repository) : base(repository)
		{
		}
	}    
}
