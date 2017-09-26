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
	[Service(ServiceType = typeof(IChannelService))]
	public class ChannelService : Service<Channel, IChannelRepository>, IChannelService
	{
		public ChannelService(IChannelRepository repository) : base(repository)
		{
		}

		public bool Exist(Channel channel)
		{
			return GetAll().Any(c =>
			c.TimeBandBase.ParentId == channel.TimeBandBase.ParentId
			&& c.TimeBandBase.Name == channel.TimeBandBase.Name);
		}
	}
}
