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
	[Service(ServiceType = typeof(IContentMetadataValueService))]
	public class ContentMetadataValueService : Service<ContentMetadataValue, IContentMetadataValueRepository>, IContentMetadataValueService
    {
		public ContentMetadataValueService(IContentMetadataValueRepository repository) : base(repository)
		{
		}
	}    
}
