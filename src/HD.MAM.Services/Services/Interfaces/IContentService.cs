using HD.MAM.ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace HD.MAM.Web.Services
{
	public interface IContentService : IService<Content>
	{
		Task<Content> FindByCodeAsync(string code);
		Task<bool> ExistCodeAsync(string code);		
	}    
}
