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
	[Service(ServiceType = typeof(IContentService))]
	public class ContentService : Service<Content, IContentRepository>, IContentService
	{
		public ContentService(IContentRepository repository) : base(repository)
		{			
		}

		public Task<Content> FindByCodeAsync(string code)
		{
			var result = _repository.List().Where(s => s.Code == code).FirstOrDefaultAsync();
			return result;
		}
		public async Task<bool> ExistCodeAsync(string code)
		{
			var result = await _repository.List()
				.AnyAsync(s => s.Code == code);

			return result;
		}
		
	}    
}
