using System;
using System.Collections.Generic;
using System.Text;
using HD.Station.MediaAssets.Entities;
using HD.Station.MediaAssets.Repositories;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.Station.MediaAssets.Core.Services;


namespace HD.Station.MediaAssets.Services
{
	[Service(ServiceType = typeof(IMimeTypeService))]
	public class MimeTypeService : Service<MimeType, IMimeTypeRepository>, IMimeTypeService
    {
		public MimeTypeService(IMimeTypeRepository repository) : base(repository)
		{
		}
	}    
}
