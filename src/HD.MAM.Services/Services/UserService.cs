using HD.Station;
using HD.MAM.ApplicationCore.Entities.Security;
using HD.MAM.ApplicationCore.Repositories.Security;

namespace HD.MAM.Web.Services
{
    [Service(ServiceType = typeof(IUserService))]
	public class UserService : Service<User, IUserRepository>, IUserService
	{
		public UserService(IUserRepository repository) : base(repository)
		{
		}
	}
}
