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
	[Service(ServiceType = typeof(IAnnexContractService))]
	public class AnnexContractService : Service<AnnexContract, IAnnexContractRepository>, IAnnexContractService
	{
		public AnnexContractService(IAnnexContractRepository repository) : base(repository)
		{
		}
	}
}
