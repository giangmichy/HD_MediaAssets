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
	[Service(ServiceType = typeof(ISceneService))]
	public class SceneService : Service<Scene, ISceneRepository>, ISceneService
    {
		public SceneService(ISceneRepository repository) : base(repository)
		{
		}
	}    
}
