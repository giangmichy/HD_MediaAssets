using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.MediaAssets.ApplicationCore.Entities;
using HD.MediaAssets.ApplicationCore.Data;
using System.Threading.Tasks;
using HD.MediaAssets.ApplicationCore.Repositories;
using Microsoft.EntityFrameworkCore;
using HD.Station;

namespace HD.MediaAssets.ApplicationCore.Repositories
{
	[Service(ServiceType = typeof(IChannelRepository))]
	public class ChannelRepository :  Repository<Channel>, IChannelRepository
	{
		public ChannelRepository(IDataContext context) : base(context)
		{
		}		
		public override IQueryable<Channel> Get(Guid id)
		{
			return _context.Query<Channel>()
				.Where(c => c.Id == id)
				.Include(c => c.TimeBandBase);
		}		

		public override IQueryable<Channel> List()
		{
			return _context.Query<Channel>()
				.Include(c => c.TimeBandBase);

		}
	}
}
