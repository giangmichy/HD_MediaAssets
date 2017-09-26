using HD.MediaAssets.ApplicationCore.Entities.Security;
using HD.MediaAssets.Web.Models;
using HD.MediaAssets.Web.Services;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Features.Manager
{
    [Area("Manager")]
	[Authorize]
	public class UserGroupController : Controller
	{
		private IHostingEnvironment hostingEnv;
		private readonly UserManager<HD.MediaAssets.Entities.Entities.Security.User> _userManager;
		private IUserService _userService;
		private IPermissionService _modulePermissionService;

		private IUserGroupService _userGroupService;

		public UserGroupController(IHostingEnvironment env,
			UserManager<HD.MediaAssets.Entities.Entities.Security.User> userManager,
			IUserGroupService userGroupService,
			IUserService userService,
			IPermissionService modulePermissionService)
		{
			_userGroupService = userGroupService;
			this.hostingEnv = env;
			_userManager = userManager;
			_userService = userService;
			_modulePermissionService = modulePermissionService;
		}

		public async Task<IActionResult> Index()
		{

			return View();
		}
		[HttpGet]
		public async Task<IActionResult> Create(Guid id)
		{
			var viewModel = new UserGroupCreateIndexViewMode() {
				ParentId = id,
			};
			return View(viewModel);
		}

		[HttpPost]
		public async Task<IActionResult> Create(UserGroupCreateIndexViewMode model)
		{
			var group = new Group()
			{
				ParentId = model.ParentId,
				Name = model.UserGroup.UserGroupName,
			};
			var result = await _userGroupService.Create(group);

			return Json(result);
		}
		[HttpGet]
		public async Task<IActionResult> GetAllUserGroup(DataSourceRequest request)
		{
			var _user = await _userManager.GetUserAsync(User);
		//	var allGroups = await _userGroupService.GetAll();
			var inheritGroups = await _userGroupService.GetAllGroupOfAdminCanSet(_user.Id);
			var model = new List<UserGroupViewModel>();
			foreach (var item in inheritGroups)
			{
				if (!model.Any(a => a.id == item.Id)) // check exist
				{
					model.Add(new UserGroupViewModel()
					{
						//	UserGroupDescription = item.UserGroupDescription,
						id = item.Id,
						UserGroupName = item.Name,
						parentId = item.ParentId,
					});

				}
			}
			foreach (var group in model)
			{
				if (!model.Any( u => u.id == group.parentId)) // check group has not parent in list group
				{
					group.parentId = null;
				}
			}
			return Json(model);
		}
		[HttpGet]
		public async Task<IActionResult> GetAllGroupOfCurentUserCanSet(Guid userId)
		{
			var _user = await _userManager.GetUserAsync(User);
			var groupOfAdminCanSet = await _userGroupService.GetAllGroupOfAdminCanSet(_user.Id);
			var groupOfUserCanSet = await _userGroupService.GetAllGroupOfUserCanSet(userId);
			


			var inheritGroups = new List<Group>();

			foreach (var groupOfAdmin in groupOfAdminCanSet)
			{
				foreach (var groupOfUser in groupOfUserCanSet)
				{
					if (groupOfAdmin.Id == groupOfUser.Id)
					{
						if (!inheritGroups.Any(a => a.Id == groupOfUser.Id)) // check exist
						{
							inheritGroups.Add(groupOfUser);
						}
					}
				}
			}

			var model = new List<UserGroupViewModel>();

			foreach (var item in inheritGroups)
			{
				model.Add(new UserGroupViewModel()
				{
					//	UserGroupDescription = item.UserGroupDescription,
					id = item.Id,
					UserGroupName = item.Name,
					parentId = item.ParentId,
				});
			}
			foreach (var group in model)
			{
				if (!model.Any(u => u.id == group.parentId)) // check group has not parent in list group
				{
					group.parentId = null;
				}
			}
			return Json(model);
		}

		[HttpGet]
		public async Task<IActionResult> LoadPermission(Guid id)
		{
			var model = new LoadPermissionIndexViewModel() {
				UserGroupID = id,
			};
			return View(model);
		}

		[HttpPost]
		public async Task<IActionResult> SetPermission(Guid groupId,IEnumerable<Guid> permissionIds)
		{
			var group = await _userGroupService.Get(groupId).FirstOrDefaultAsync();

			var groupPermissions = group.GroupPermissions;
			var newPermissionIds = new HashSet<Guid>(permissionIds);
			var oldPermissionIds = new HashSet<Guid>(groupPermissions.Select(gp => gp.PermissionId));
			// TODO: check valid perrmission
			int result = -1;
			if (permissionIds.Count() > 0)
			{
                // remove perrmission
                groupPermissions.Where(gp => newPermissionIds.Contains(gp.PermissionId))
                    .ToList().ForEach(g => group.GroupPermissions.Remove(g));

				// Add new perrmission
				foreach (var permissionId in newPermissionIds.Where(id => !oldPermissionIds.Contains(id)))
				{
					group.GroupPermissions.Add(new Group_Permission() {
						PermissionId = permissionId,
						GroupId = groupId,
					});
				}
				result = await _userGroupService.Update(group);

			}
			return Json(result);
		}
		[HttpGet]
		public async Task<IActionResult> GetAllModule(DataSourceRequest request, Guid id)
		{

			//	var modules = await _modulePermissionService.GetAllModule();
			var _adminUser = await _userManager.GetUserAsync(User);
			var adminUser = await _userService.Get(_adminUser.Id).FirstOrDefaultAsync();
			var groupsOfAdmin = adminUser.GroupUsers;

			var permissionsOfAdmin = new List<Group_Permission>();
			foreach (var group in groupsOfAdmin)
			{
				var _group = await _userGroupService.Get(group.GroupId).FirstOrDefaultAsync();
				foreach (var permissionGroup in _group.GroupPermissions)
				{
					if (!permissionsOfAdmin.Any(p => p.PermissionId == permissionGroup.PermissionId)) // check exist
					{
						permissionsOfAdmin.Add(permissionGroup);
					}
				}
			}

			var thisUserGroup = await _userGroupService.Get(id).FirstOrDefaultAsync();
			var parentOfThisGroup = thisUserGroup.Parent;
			var permissionOfParentGroup = new List<Group_Permission>();
			if (parentOfThisGroup != null) // normal group
			{
				permissionOfParentGroup.AddRange(parentOfThisGroup.GroupPermissions);
				
			}
			else // root group
			{
				permissionOfParentGroup.AddRange(thisUserGroup.GroupPermissions);
			}



			var permissionsGroup = new List<Group_Permission>();


			// join permission of parrent group and admin perrmisson

			foreach (var permissionParent in permissionOfParentGroup)
			{
				foreach (var permissionsAdmin in permissionsOfAdmin)
				{
					if ((permissionParent.PermissionId == permissionsAdmin.PermissionId)) // TODO: equa object
					{
						permissionsGroup.Add(permissionParent);
					}
				}
			}

			var permissions = new List<Permission>();

			foreach (var permissionGroup in permissionsGroup)
			{
				var permission = await _modulePermissionService.Get(permissionGroup.PermissionId).FirstOrDefaultAsync();
				permissions.Add(permission);
			}

			var permissionInGroup = thisUserGroup.GroupPermissions;


			var model = new List<PermissionViewModel>();

			//foreach (var item in modules)
			//{
			//	model.Add(new ModuleViewModel()
			//	{
			//		ModuleDescription = item.ModuleDescription,
			//		id = item.ModuleId,
			//		ModuleName = item.ModuleName,
			//		parentId = item.ParentModuleId,
			//	});
			//}
			foreach (var item in permissions)
			{
				model.Add(new PermissionViewModel()
				{
					id = item.Id,
					DisplayName = item.DisplayName,
					PermissionName = item.Value,
					parentId = item.ParentId,
					HasPermission = false,
				});
			}


			for (int q = 0; q < model.Count; q++)
			{
				for (int i = 0; i < permissionInGroup.Count; i++)
				{
					if (permissionInGroup.ElementAt(i).PermissionId == model.ElementAt(q).id)
					{
						model.ElementAt(q).HasPermission = true;
					}
				}
			}

			return Json(model);
		}
	}
}