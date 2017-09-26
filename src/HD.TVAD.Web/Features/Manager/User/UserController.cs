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
	public class UserController : Controller
	{
		private IHostingEnvironment hostingEnv;

		private IUserGroupService _userGroupService;
		private IUserService _userService;
		private readonly UserManager<HD.MediaAssets.Entities.Entities.Security.User> _userManager;
		private readonly SignInManager<HD.MediaAssets.Entities.Entities.Security.User> _signInManager;

		public UserController(IHostingEnvironment env,
			UserManager<HD.MediaAssets.Entities.Entities.Security.User> userManager,
			SignInManager<HD.MediaAssets.Entities.Entities.Security.User> signInManager,
			IUserGroupService userGroupService,
			IUserService userService)
		{
			_userGroupService = userGroupService;
			_userService = userService;
			this.hostingEnv = env;
			_userManager = userManager;
			_signInManager = signInManager;
		}

		public async Task<IActionResult> Index()
		{

			return View();
		}

		[HttpGet]
		public async Task<IActionResult> SetGroup(Guid id)
		{
			var viewModel = new SetGroupIndexViewModel()
			{
				UserId = id,
			};
			return View(viewModel);
		}

		[HttpGet]
		public async Task<IActionResult> GetAllUser(DataSourceRequest request)
		{

			var users = await _userService.GetAll().ToListAsync();
			var _userAdmin = await _userManager.GetUserAsync(User);
			var userAdmin = await _userService.Get(_userAdmin.Id).FirstOrDefaultAsync();
			var inheritGroupsOfAdmin = await _userGroupService.GetAllGroupOfAdminCanSet(_userAdmin.Id);
			var resultUser = new List<User>();
			foreach (var user in users)
			{
				if (user.GroupUsers.Count == 0)
				{
					resultUser.Add(user); // not belong group yet can set
				}
				else
				{
					foreach (var group in user.GroupUsers)
					{
						foreach (var adminGroup in inheritGroupsOfAdmin)
						{
							if (adminGroup.Id == group.GroupId)
							{
								if (!resultUser.Contains(user))
								{
									resultUser.Add(user);
								}
							}
						}
					}

				}
			}
			var model = new List<UserViewModel>();

			foreach (var item in resultUser)
			{
				model.Add(new UserViewModel()
				{
					UserName = item.Name,
					FullName = item.FullName,
					Email = item.Email,
					PhoneNumber = item.PhoneNumber,
					Activated = item.Active,
					UserId = item.Id,
				//	Deleted = item.Deleted
				});
			}
			return Json(model);
		}
		[HttpPost]
		public async Task<IActionResult> GetAllGroup()
		{

			return View();
		}

		[HttpGet]
		public async Task<IActionResult> GetAllGroupOfUser(Guid userId)
		{
			//var _user = await _userManager.GetUserAsync(User);
			var user = await _userService.Get(userId).FirstOrDefaultAsync();
			var groups = user.GroupUsers;
			var model = new List<UserGroupViewModel>();

			foreach (var item in groups)
			{
				model.Add(new UserGroupViewModel()
				{
					id = item.GroupId
				});
			}
			return Json(model);
		}


		[HttpPost]
		public async Task<IActionResult> SetGroup(Guid userId, IEnumerable<Guid> groupIds)
		{
			//TODO: Check admin perrmission
			var user = await _userService.Get(userId).FirstOrDefaultAsync();

			var groupUsers = user.GroupUsers;
			var newGroupIds = new HashSet<Guid>(groupIds);
			var oldGroupIds = new HashSet<Guid>(groupUsers.Select(gp => gp.GroupId));
			// TODO: check valid perrmission
			int result = -1;
			if (groupIds.Count() > 0)
			{
                // remove perrmission
                groupUsers.Where(gp => newGroupIds.Contains(gp.GroupId))
                    .ToList().ForEach(gu => user.GroupUsers.Remove(gu));

				// Add new perrmission
				foreach (var groupId in newGroupIds.Where(id => !oldGroupIds.Contains(id)))
				{
					user.GroupUsers.Add(new Group_User()
					{
						UserId = userId,
						GroupId = groupId,
					});
				}
				result = await _userService.Update(user);

			}
			return Json(result);
		}
	}
}