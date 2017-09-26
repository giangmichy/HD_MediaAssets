using HD.MediaAssets.ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace HD.MediaAssets.Web.Services
{
    public interface IChannelService : IService<Channel>
	{
		bool Exist(Channel channel);
	}
}
