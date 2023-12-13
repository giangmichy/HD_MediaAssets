using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using HD.Station.HumanResource;
using HD.Station.Security;
using HD.Station.Security.Data;
using HD.Workflow;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.Extensions.Localization;

namespace HD.Station.Contents.Authorization
{
    public class GroupClaimsManager : Security.Services.GroupClaimsManager, IResourceClaimsManager<Groups>
    {

        private IActivityStore _activityStore;

        public GroupClaimsManager(IServiceProvider serviceProvider, ICurrentUserAccessor<Users> currentUserAccessor, IUserStore userManager, IHDRoleStore<Roles> roleStore, IStringLocalizer<Security.Services.GroupClaimsManager> localizer, IActivityStore activityStore, IResourceAssignmentOperationFactory operationFactory) : base(serviceProvider, currentUserAccessor, userManager, roleStore, localizer, operationFactory)
        {
            _activityStore = activityStore;
        }

        public override async Task<IEnumerable<OperationViewModel>> GetOperationsAsync(Users user)
        {
            var originalOperations = await base.GetOperationsAsync(user);
            var operations = originalOperations.Concat(new List<OperationViewModel>()
            {
                new OperationViewModel
                {
                    Name = "ListContent",
                    Label = "List contents"
                },
                new OperationViewModel
                {
                    Name = "ReadContent",
                    Label = "View contents"
                },
                new OperationViewModel
                {
                    Name = "UpdateContent",
                    Label = "Edit contents"
                },
                new OperationViewModel
                {
                    Name = "DeleteContent",
                    Label = "Delete contents"
                },
                new OperationViewModel
                {
                    Name = "AdminDelete",
                    Label = "Admin delete contents"
                },
                new OperationViewModel
                {
                    Name = "Download",
                    Label = "Download"
                },
                 new OperationViewModel
                {
                    Name = "Material",
                    Label = "Material"
                },
                new OperationViewModel
                {
                    Name = "AdminIngest",
                    Label = "Admin Ingest"
                },
                new OperationViewModel
                {
                    Name = "ApprovalAsset",
                    Label = "Approval Asset"
                }
                //new OperationViewModel
                //{
                //    Name = "AdminUpdate",
                //    Label = "Admin update contents"
                //}
            });

            var activityOperations = (await _activityStore.FindAllAsync(a =>
                (a.Key.Contains("approve") || a.Key.Contains("upload")
                || a.Key.Contains("ingest") || a.Key.Contains("export"))
                || a.Key.Contains("user_task")
                && !a.Disabled
                ))
                .Select(a => new OperationViewModel
                {
                    Name = a.Key.ToLower(),
                    Label = a.Name,
                    Description = a.Description
                });

            return operations.Concat(activityOperations);
        }

        public virtual void AppendTree(ResourceClaimViewModel root, List<Groups> data, List<Guid> targetUserGroupsId,
            Groups targetMainGroup, List<Guid> currentUserGroupsAssignmentId, IEnumerable<Guid> inheritedFromUserGroupsIds)
        {
            root.Childs = root.Childs ?? new List<ResourceClaimViewModel>();
            (root.Childs as List<ResourceClaimViewModel>).AddRange(
                data
                .Where(g => (root.Value == null && (g.ParentId == null || g.ParentId == Guid.Empty || !data.Any(g1 => g1.Id == g.ParentId)))
                    || (root.Value != null && root.Value == g.ParentId.ToString())
                )
                .Select(groups =>
                {
                    var managed = targetMainGroup?.Id == groups.Id;
                    var inherited = !currentUserGroupsAssignmentId.Contains(groups.Id) || inheritedFromUserGroupsIds.Contains(groups.Id);
                    return new ResourceClaimViewModel
                    {
                        Value = groups.Id.ToString(),
                        Label = groups.Name,
                        Description = (!string.IsNullOrWhiteSpace(groups.Description) ? groups.Description : "") + (managed ? $" - {Localizer["managed"]}" : inherited ? $" - {Localizer["inherited"]}" : ""),
                        Allowed = targetUserGroupsId.Contains(groups.Id) || inheritedFromUserGroupsIds.Contains(groups.Id),
                        AllowInherited = managed || inherited,
                        Expanded = true
                    };
                }));
            foreach (var child in root.Childs)
            {
                AppendTree(child, data, targetUserGroupsId, targetMainGroup, currentUserGroupsAssignmentId, inheritedFromUserGroupsIds);
            }
        }

        public override async Task<IEnumerable<ResourceClaimViewModel>> GetResourcesAsync(Users user, OperationAuthorizationRequirement operation = null)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }
            var currentUser = await CurrentUserAccessor.GetCurrentUserAsync();
            var currentUserGroupsAssignment = await GetAssignedResourcesAsync(currentUser, PermissionRequirement.Assignment, CurrentUserAccessor.ClaimsPrincipal.IsInRole("god"), true);
            var currentUserGroupsAssignmentId = currentUserGroupsAssignment
               .Select(c => c.Id)
                .ToList();

            var targetUserGroups = await GetAssignedResourcesAsync(user, operation);
            var targetUserGroupsId = targetUserGroups
                .Select(g => g.Id)
                .Where(i => i != Guid.Empty).ToList();

            var targetUserGroupsInherited = await GetInheritedResourcesAsync(user, operation);
            var targetUserGroupsInheritedIds = targetUserGroupsInherited
                .Select(g => g.Id)
                .Where(i => i != Guid.Empty).ToList();

            Groups mainGroup = null;
            if (operation.IsEquals(PermissionRequirement.Allow))
            {
                var (state, targetMainGroup) = await GroupStore.GetMainGroupAsync(user);
                mainGroup = targetMainGroup;
            }
            var managedGroupsId = new List<Guid>();

            var root = new ResourceClaimViewModel();
            AppendTree(root,
                currentUserGroupsAssignment
                .Concat(targetUserGroups.Where(g => !currentUserGroupsAssignmentId.Contains(g.Id)))
                .ToList(),
                targetUserGroupsId, mainGroup, currentUserGroupsAssignmentId, targetUserGroupsInheritedIds);

            return root.Childs;
        }

        public virtual async Task<IEnumerable<Groups>> GetInheritedResourcesAsync(Users user, OperationAuthorizationRequirement operation = null)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }
            var claimType = operation == null || operation.Equals(PermissionRequirement.Allow)
                || operation.Equals(PermissionRequirement.Assignment)
                ? HDClaimTypes.GroupClaimType
                : operation.GetClaimType(HDClaimTypes.GroupClaimType)
            ;

            var groups = await GroupStore.GetGroupsAsync(user);
            var claims = await GroupStore.GetClaimsAsync(groups, claimType);
            var ids = claims.GetGuidValues();
            // donot need to display children levels
            //var (state, recursiveIds) = await GroupStore.GetGroupIdReportsAsync(ids.ToArray());
            //if (state.Succeeded)
            //{
            //    ids = recursiveIds.Select(g => g.Id).ToArray();
            //}
            return (await GroupStore.QueryByIdsAsync(ids.Distinct().ToArray())).Where(g => !g.Disabled);

        }
        #region groups
        public async Task<IEnumerable<OperationViewModel>> GetOperationsAsync(Groups target)
        {
            var operations = await _operationFactory.GetOperationsAsync<Groups, Groups>();
            var contentOperations = new List<OperationViewModel>()
            {
                new OperationViewModel
                {
                    Name = "ListContent",
                    Label = "List contents"
                },
                new OperationViewModel
                {
                    Name = "ReadContent",
                    Label = "View contents"
                },
                new OperationViewModel
                {
                    Name = "UpdateContent",
                    Label = "Edit contents"
                },
                new OperationViewModel
                {
                    Name = "DeleteContent",
                    Label = "Delete contents"
                },
                new OperationViewModel
                {
                    Name = "AdminDelete",
                    Label = "Admin delete contents"
                },
                new OperationViewModel
                {
                    Name = "Download",
                    Label = "Download"
                },
                 new OperationViewModel
                {
                    Name = "Material",
                    Label = "Material"
                },
                new OperationViewModel
                {
                    Name = "AdminIngest",
                    Label = "Admin Ingest"
                },
                new OperationViewModel
                {
                    Name = "ApprovalAsset",
                    Label = "Approval Asset"
                }
            };

            var activityOperations = (await _activityStore.FindAllAsync(a =>
                (a.Key.Contains("approve") || a.Key.Contains("upload")
                || a.Key.Contains("ingest") || a.Key.Contains("export")
                || a.Key.Contains("user_task")
                ) && !a.Disabled))
                .Select(a => new OperationViewModel
                {
                    Name = a.Key.ToLower(),
                    Label = a.Name,
                    Description = a.Description
                });

            return contentOperations.Concat(activityOperations).Concat(operations);
        }


        public async Task<IEnumerable<ResourceClaimViewModel>> GetResourcesAsync(Groups group, OperationAuthorizationRequirement operation = null)
        {
            if (group == null)
            {
                throw new ArgumentNullException(nameof(group));
            }
            operation = operation ?? PermissionRequirement.Allow;
            var currentUser = await CurrentUserAccessor.GetCurrentUserAsync();
            var currentUserGroupsAssignment = await GetAssignedResourcesAsync(currentUser, PermissionRequirement.Assignment, CurrentUserAccessor.ClaimsPrincipal.IsInRole("god"), true);
            var currentUserGroupsAssignmentId = currentUserGroupsAssignment
               .Select(c => c.Id)
                .ToList();

            var targetUserGroups = await GetAssignedResourcesAsync(group, operation);
            var targetUserGroupsId = targetUserGroups
                .Select(g => g.Id)
                .Where(i => i != Guid.Empty).ToList();

            var managedGroupsId = new List<Guid>();

            var root = new ResourceClaimViewModel();
            AppendTree(root,
                currentUserGroupsAssignment
                .Concat(targetUserGroups.Where(g => !currentUserGroupsAssignmentId.Contains(g.Id)))
                .ToList(),
                targetUserGroupsId, operation.IsEquals(PermissionRequirement.Allow) || operation.IsEquals(PermissionRequirement.Assignment) ? group : null, currentUserGroupsAssignmentId);

            return root.Childs;
            throw new NotImplementedException();
        }

        public virtual async Task<IEnumerable<Groups>> GetAssignedResourcesAsync(Groups group, OperationAuthorizationRequirement operation = null, bool isGod = false, bool recursive = false)
        {
            if (group == null)
            {
                throw new ArgumentNullException(nameof(group));
            }
            operation = operation ?? PermissionRequirement.Allow;
            if (PermissionRequirement.Allow.Equals(operation))
            {
                return (await GroupStore.GetGroupsAsync(group)).Where(g => !g.Disabled);
            }
            else if (PermissionRequirement.Assignment.Equals(operation) && isGod)
            {
                return (await GroupStore.FindAllAsync(g => !g.Disabled)).ToList();
            }
            else
            {
                var claimType = HDClaimTypes.GroupClaimType + "#" + operation.Name.ToLower();
                var claims = await GroupStore.GetClaimsAsync(group, claimType);
                var ids = claims.GetGuidValues();
                if (recursive)
                {
                    var (state, recursiveIds) = await GroupStore.GetGroupIdReportsAsync(ids.ToArray());
                    if (state.Succeeded)
                    {
                        ids = recursiveIds.Select(g => g.Id).ToArray();
                    }
                }
                return (await GroupStore.QueryByIdsAsync(ids.ToArray())).Where(g => !g.Disabled);
            }

        }

        public async Task<ResourceClaimsResult> GetResourcesAsync(Groups target, ResourceClaimsRequest request)
        {

            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }
            var operation = request.Operation ?? PermissionRequirement.Allow;
            var currentUser = await CurrentUserAccessor.GetCurrentUserAsync();
            var currentUserGroupsAssignment = (await GetAssignedResourcesAsync(currentUser, PermissionRequirement.Assignment,
                 CurrentUserAccessor.ClaimsPrincipal.IsInRole("god"), true)).ToList();
            var all = currentUserGroupsAssignment;
            var currentUserGroupsAssignmentId = currentUserGroupsAssignment
               .Select(c => c.Id)
                .ToList();

            var targetUserGroups = await GetAssignedResourcesAsync(target, operation);
            var targetUserGroupsId = targetUserGroups
                .Select(g => g.Id)
                .Where(i => i != Guid.Empty).ToList();
            if (!string.IsNullOrWhiteSpace(request.FilterText))
            {
                var filterText = request.FilterText;
                currentUserGroupsAssignment = currentUserGroupsAssignment.Where(u =>
                 u.Name.Contains(filterText, StringComparison.OrdinalIgnoreCase) || (!string.IsNullOrEmpty(u.Description) && u.Description.Contains(filterText, StringComparison.OrdinalIgnoreCase))).ToList();
            }
            if (request.FilterAllowed)
            {
                currentUserGroupsAssignment = currentUserGroupsAssignment.Where(g => targetUserGroupsId.Contains(g.Id)).ToList();
            }
            if (request.FilterNotAllowed)
            {
                currentUserGroupsAssignment = currentUserGroupsAssignment.Where(g => !targetUserGroupsId.Contains(g.Id)).ToList();
            }

            if (!string.IsNullOrWhiteSpace(request.FilterText) || request.FilterAllowed || request.FilterNotAllowed)
            {
                var parentIds = new List<Guid>();
                var currents = currentUserGroupsAssignment;
                while (currents.Any(a => a.ParentId.HasValue))
                {
                    var ids = currents.Where(a => a.ParentId.HasValue).Select(a => a.ParentId.Value);
                    parentIds.AddRange(ids);
                    currents = all.Where(a => ids.Contains(a.Id)).ToList();
                }
                var parents = all.Where(a => parentIds.Contains(a.Id)).Where(a => !currentUserGroupsAssignment.Select(a => a.Id).Contains(a.Id));
                currentUserGroupsAssignment.AddRange(parents);
            }

            var managedGroupsId = new List<Guid>();

            var root = new ResourceClaimViewModel()
            {
                Expanded = true
            };
            AppendTree(root,
                currentUserGroupsAssignment
                .Concat(targetUserGroups.Where(g => !currentUserGroupsAssignmentId.Contains(g.Id)))
                .ToList(),
                targetUserGroupsId, operation.IsEquals(PermissionRequirement.Allow) || operation.IsEquals(PermissionRequirement.Assignment) ? target : null, currentUserGroupsAssignmentId);

            return new ResourceClaimsResult
            {
                Data = root.Childs,
                Request = request
            };
        }


        public Task<IEnumerable<Groups>> GetTargetsByClaimAsync(Claim claim, Groups type)
        {
            throw new NotImplementedException();
        }

        public async Task<OperationResult> SetResourcesAsync(Groups group, OperationAuthorizationRequirement operation, params ResourceClaimViewModel[] resources)
        {
            if (group == null)
            {
                throw new ArgumentNullException(nameof(group));
            }
            var currentUser = await CurrentUserAccessor.GetCurrentUserAsync();
            var currentUserGroupsAssignment = await GetAssignedResourcesAsync(currentUser, PermissionRequirement.Assignment,
                CurrentUserAccessor.ClaimsPrincipal.IsInRole("god"), true);
            var managedGroupsId = currentUserGroupsAssignment.Select(g => g.Id.ToString().ToLower());

            var claimValues = resources.Where(r => r.Allowed).Where(r => managedGroupsId.Contains(r.Value.ToLower()))
                .Select(r => r.Value.ToLower()).ToList();
            var claimValuesNeedRemove = resources.Where(r => !r.Allowed).Where(r => managedGroupsId.Contains(r.Value.ToLower()))
                .Select(r => r.Value.ToLower()).ToList();
            var claimType = HDClaimTypes.GroupClaimType + "#" + operation.Name.ToLower();
            var result = await GroupStore.ReplaceClaimValuesAsync(group, claimType, claimValuesNeedRemove, claimValues.ToArray());
            if (result.Succeeded)
            {
                return new OperationResult().OperationSucceeded("Group's groups have been changed.");
            }
            return result;
        }
        #endregion
    }
}
