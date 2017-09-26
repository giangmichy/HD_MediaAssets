using System;
using System.Collections.Generic;
using System.Text;
using HD.MediaAssets.ApplicationCore.Entities.Storage;
using HD.MediaAssets.ApplicationCore.Repositories;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.Station;


namespace HD.MediaAssets.Web.Services
{
	[Service(ServiceType = typeof(IFileExtensionService))]
	public class FileExtensionService : Service<FileExtension, IFileExtensionRepository>, IFileExtensionService
    {
		public FileExtensionService(IFileExtensionRepository repository) : base(repository)
		{
		}
	}    
}
