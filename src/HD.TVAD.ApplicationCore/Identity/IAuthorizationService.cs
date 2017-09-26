
namespace HD.MediaAssets.ApplicationCore.Identity
{
	public interface IAuthorizationTvadService
	{
		bool CheckPermission(string userName, ModuleType module, PermissionActionType action);
	}
}