using HD.Station.MediaAssets.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.MediaAssets.Services
{
	public interface IContentService : IService<Content>
	{
		Task<Content> FindByCodeAsync(string code);
		Task<bool> ExistCodeAsync(string code);		
	}    
}
