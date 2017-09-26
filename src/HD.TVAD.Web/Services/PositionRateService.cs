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
	[Service(ServiceType = typeof(IPositionRateService))]
	public class PositionRateService : Service<PositionRate, IPositionRateRepository>, IPositionRateService
	{
		private new IPositionRateRepository _repository;
		public PositionRateService(IPositionRateRepository repository) : base(repository)
		{
			_repository = repository;
		}

		public IQueryable<PositionRate> GetAllIncludeTimeBand()
		{
			return _repository.ListIncludeTimeBand();
		}
		
	}
}
