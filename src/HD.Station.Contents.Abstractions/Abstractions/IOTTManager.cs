using HD.Station.Contents.Data;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents
{
	public interface IOTTManager : IManager<OTT,Guid>
	{
		//OTT
		Task<(OperationResult State, OTT Value)> GetInfoOTT(Guid contentId);
		//CRUD
	}
}
