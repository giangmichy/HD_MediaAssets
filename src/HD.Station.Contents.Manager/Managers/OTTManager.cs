using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Manager
{
	public class OTTManager : ManagerBase<OTT, Guid>, IOTTManager
	{
		public OTTManager(IServiceProvider serviceProvider, IOTTStore iOTTStore) : base(serviceProvider, iOTTStore)
		{

		}

		public Task<(OperationResult State, OTT Value)> GetInfoOTT(Guid contentId)
		{
			return base.GetByIdAsync(contentId);
		}
	}
}
