using HD.Station;
using HD.MediaAssets.ApplicationCore.Entities.Security;
using HD.MediaAssets.ApplicationCore.Repositories.Security;

namespace HD.MediaAssets.Web.Services
{
    [Service(ServiceType = typeof(IUserService))]
	public class UserService : Service<User, IUserRepository>, IUserService
	{
		public UserService(IUserRepository repository) : base(repository)
		{
		}
	}
}
