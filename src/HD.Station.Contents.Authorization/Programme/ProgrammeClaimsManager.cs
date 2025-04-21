using System;
using System.Collections.Generic;
using System.Text;
using HD.Station.Security.Data;
using HD.Station.Contents.Stores;
using HD.Workflow;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.Extensions.Localization;
using HD.Station.HumanResource;
using HD.Station.Contents.Data;
using Microsoft.Extensions.Logging;

namespace HD.Station.Security
{
    public class ProgrammeClaimsManager : GroupResourceClaimsManager<Users, Roles, Groups>,
        IResourceClaimsManager<Users>, IResourceClaimsManager<Groups>
    {
        private readonly IActivityStore _activityStore;
        private readonly ISecurityGroupStore<Groups, Users, Roles> _groupStore;
        private readonly IProgrammeStore _programmeStore;

        private readonly IProgramChannelStore _programChannelStore;

        private readonly ICurrentUserAccessor<Users> _currentUserAccessor;

        private IUserStore _userStore;
        private IStringLocalizer _localizer;

        protected IResourceAssignmentOperationFactory OperationFactory;

        private ILogger _logger;

        public ProgrammeClaimsManager(IActivityStore activityStore,
            IProgrammeStore programmeStore,
            ICurrentUserAccessor<Users> currentUserAccessor,
            ISecurityGroupStore<Groups, Users, Roles> groupStore,
            IUserStore userStore,
            IProgramChannelStore programChannelStore,
            IStringLocalizer<ProgrammeClaimsManager> localizer,
            IResourceAssignmentOperationFactory operationFactory,
            ILogger<ProgrammeClaimsManager> logger
            )
        {
            _activityStore = activityStore;
            _programmeStore = programmeStore;
            _groupStore = groupStore;
            _programChannelStore = programChannelStore;
            _currentUserAccessor = currentUserAccessor;
            _userStore = userStore;
            _localizer = localizer;
            OperationFactory = operationFactory;
            _logger = logger;
        }

        #region User

        public async Task<IEnumerable<OperationViewModel>> GetOperationsAsync(Users target)
        {
            var operations = new List<OperationViewModel>
            {
                new OperationViewModel
                {
                    Name = PermissionRequirement.Allow.Name,
                    Label = "Assigned",
                    Description = "Create contents"
                },
                new OperationViewModel
                {
                    Name = PermissionRequirement.Assignment.Name,
                    Label = "For assignment"
                },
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
                    Name = "AdminUpdate",
                    Label = "Admin update contents"
                }
            };

            var activityOperations = (await _activityStore.FindAllAsync(a =>
                    (a.Key.Contains("approve") || a.Key.Contains("upload") || a.Key.Contains("ingest")
                    || a.Key.Contains("export")
                    || a.Key.Contains("user_task"))
                    && !a.Disabled
                )).Select(a => new OperationViewModel
                {
                    Name = a.Key.ToLower(),
                    Label = a.Name,
                    Description = a.Description
                });

            var approves = activityOperations.Where(a => a.Name.Contains("approve"));
            var activties = activityOperations.Where(a => !a.Name.Contains("approve"))
                .OrderBy(o => o.Name.Contains("upload") ? 0
                : o.Name.Contains("ingest") ? 1 : 2);


            var extendedOperations = await OperationFactory.GetOperationsAsync<Programme, Users>();
            return operations.Concat(approves).Concat(new OperationViewModel[]
            {
                new OperationViewModel
                {
                    Name = "Download",
                    Label = "Download"
                }
            }).Concat(activties).Concat(extendedOperations);
        }

        public Task<IEnumerable<ResourceClaimViewModel>> GetResourcesAsync(Users target, OperationAuthorizationRequirement operation = null)
        {
            throw new NotImplementedException();
        }

        public async Task<ResourceClaimsResult> GetResourcesAsync(Users target, ResourceClaimsRequest request)
        {
            var operation = request.Operation ?? PermissionRequirement.Allow;
            var currentAssigneds = await GetCurrentAssignedValuesAsync(_currentUserAccessor.ClaimsPrincipal, PermissionRequirement.Assignment);
            var currentAssignedIds = currentAssigneds.GetGuidValues();

            var targetAssigneds = await GetAssignedValuesAsync(target, operation);
            var targetAssingedIds = targetAssigneds.GetGuidValues();

            var targetGroupsAssignedIds = await GetGroupsAssignedValuesAsync(target, operation);

            var query = _programmeStore.Query().Where(p => !p.Disabled);

            var isGod = _currentUserAccessor.ClaimsPrincipal.IsGod() || _currentUserAccessor.ClaimsPrincipal.IsAdministrator();
            if (!isGod)
            {
                query = query.Where(u => currentAssignedIds.Contains(u.Id) || u.CreatedUser == _currentUserAccessor.ClaimsPrincipal.GetName());
            }

            if (!string.IsNullOrWhiteSpace(request.FilterText))
            {
                var filterText = request.FilterText;
                query = query.Where(u => u.Code.Contains(filterText)
                || u.Name.Contains(filterText) || u.Description.Contains(filterText));
            }

            if (request.FilterAllowed)
            {
                var ids = targetAssingedIds.Concat(targetGroupsAssignedIds).Distinct();
                query = query.Where(g => ids.Contains(g.Id));
            }
            if (request.FilterNotAllowed)
            {
                var ids1 = targetAssingedIds.Concat(targetGroupsAssignedIds).Distinct();
                query = query.Where(g => !ids1.Contains(g.Id));
            }

            var total = query.Count();
            var programmes = query
                .OrderBy(p => p.Code).ThenBy(p => p.Name).ThenBy(p => p.Description)
                .Skip((request.Page > 0 ? request.Page - 1 : 0) * request.PageSize).Take(request.PageSize).ToList();

            var data = new ResourceClaimViewModel()
            {
                Label = "/",
                Expanded = true
            };

            var programIds = programmes.Select(p => p.Id).ToList();
            var programChannelsQuery = _programChannelStore.Query().Where(p => programIds.Contains(p.ProgrammeId) && !p.Channel.Disabled)
                .Select(p => new { p.ProgrammeId, ChannelName = p.Channel.Name });
            var programChannels = await _programChannelStore.GetResultAsync(programChannelsQuery);

            var grouppedChannels = programChannels.DistinctBy(p => p.ProgrammeId)
                .GroupBy(p => p.ChannelName);

            if (grouppedChannels.Count() > 1) {

                data.Childs = grouppedChannels.Select(g => new ResourceClaimViewModel
                {
                    Label = g.Key,
                    Description = g.Key,
                    Expanded = false,
                    Childs = programmes.Where(p => g.Any(pc => pc.ProgrammeId == p.Id)).Select(p =>
                    {
                        var inherited = targetGroupsAssignedIds.Contains(p.Id);
                        return new ResourceClaimViewModel
                        {
                            Label = p.Name,
                            Value = p.Id.ToString(),
                            Description = (p.Description ?? p.Name) + " - " + p.Code + (inherited ? $" - {_localizer["inherited"]}" : ""),
                            Allowed = targetAssingedIds.Contains(p.Id) || inherited,
                            AllowInherited = inherited
                        };
                    })
                });
            }
            else
            {
                data.Label = grouppedChannels.FirstOrDefault()?.Key ?? "/";
                data.Childs = programmes.Select(p =>
                {
                    var inherited = targetGroupsAssignedIds.Contains(p.Id);
                    return new ResourceClaimViewModel
                    {
                        Label = p.Name,
                        Value = p.Id.ToString(),
                        Description = (p.Description ?? p.Name) + " - " + p.Code + (inherited ? $" - {_localizer["inherited"]}" : ""),
                        Allowed = targetAssingedIds.Contains(p.Id) || inherited,
                        AllowInherited = inherited
                    };
                });
            }

            return new ResourceClaimsResult
            {
                Total = total,
                Data = new List<ResourceClaimViewModel>() { data },
                Request = request
            };
        }

        async Task<IEnumerable<Claim>> GetAssignedValuesAsync(Users user, OperationAuthorizationRequirement operation = null)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }

            operation = operation ?? PermissionRequirement.Allow;
            var claimType = operation.IsEquals(PermissionRequirement.Allow) ? ProgrammeAuthorizationOptions.ProgrammeClaimPrefix :
                operation.GetClaimType(ProgrammeAuthorizationOptions.ProgrammeClaimPrefix);
            return await _userStore.GetClaimsAsync(user, claimType);
        }

        async Task<IEnumerable<Guid>> GetGroupsAssignedValuesAsync(Users user, OperationAuthorizationRequirement operation = null)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }
            operation = operation ?? PermissionRequirement.Allow;
            var claimType = operation.IsEquals(PermissionRequirement.Allow) ? ProgrammeAuthorizationOptions.ProgrammeClaimPrefix :
                operation.GetClaimType(ProgrammeAuthorizationOptions.ProgrammeClaimPrefix);
            var groups = await _groupStore.GetGroupsAsync(user);
            var claims = await _groupStore.GetClaimsAsync(groups ?? new List<Groups>(), claimType);
            return claims
            .GetGuidValues();
        }

        public async Task<IEnumerable<Users>> GetTargetsByClaimAsync(Claim claim, Users type)
        {
            var result = new List<Users>();
            var (state, users) = await _groupStore.GetUsersHaveGroupClaimAsync(claim);
            if (state.Succeeded && users != null)
            {
                result.AddRange(users);
            }
            else
            {
                _logger.LogWarning("[ProgrammeClaimManager][GetUsersHaveGroupClaim] failed {0}", state.ToString());
            }

            (state, users) = await _userStore.GetUsersHaveClaimAsync(claim);
            if (state.Succeeded && users != null)
            {
                result.AddRange(users);
            }
            else
            {
                _logger.LogWarning("[ProgrammeClaimManager][GetUsersHaveClaim] failed {0}", state.ToString());
            }
            return result;
        }

        public async Task<OperationResult> SetResourcesAsync(Users target, OperationAuthorizationRequirement operation, params ResourceClaimViewModel[] resources)
        {
            operation = operation ?? PermissionRequirement.Allow;

            IEnumerable<ResourceClaimViewModel> manageds;
            var isGod = _currentUserAccessor.ClaimsPrincipal.IsInRole("god") || _currentUserAccessor.ClaimsPrincipal.IsInRole("administrators");
            if (isGod)
            {
                manageds = resources;
            }
            else
            {
                var currentAssigneds = await GetCurrentAssignedValuesAsync(_currentUserAccessor.ClaimsPrincipal, PermissionRequirement.Assignment);
                var currentAssignedIds = currentAssigneds.Select(c => c.Value.ToLower());
                manageds = resources.Where(r => currentAssignedIds.Contains(r.Value.ToLower()));
            }

            var claimType = operation.IsEquals(PermissionRequirement.Allow) ? ProgrammeAuthorizationOptions.ProgrammeClaimPrefix :
               operation.GetClaimType(ProgrammeAuthorizationOptions.ProgrammeClaimPrefix);

            var allowValues = manageds.Where(r => r.Allowed && r.Value != null && r.Value != "")
                .Select(r => r.Value.ToLower());
            var notAllowValues = manageds.Where(r => !r.Allowed && r.Value != null && r.Value != "")
                .Select(r => r.Value.ToLower());

            var result = await _userStore.ReplaceClaimValuesAsync(target, claimType, notAllowValues.ToArray(), allowValues.ToArray());
            if (result.Succeeded)
            {
                return new OperationResult().OperationSucceeded("Programme has been changed.");
            }
            return result;
        }
        #endregion
        #region Groups

        public async Task<IEnumerable<OperationViewModel>> GetOperationsAsync(Groups target)
        {
            var operations = new List<OperationViewModel>
            {
                new OperationViewModel
                {
                    Name = PermissionRequirement.Allow.Name,
                    Label = "Assigned",
                    Description = "View and create contents"
                },
                new OperationViewModel
                {
                    Name = PermissionRequirement.Assignment.Name,
                    Label = "For assignment"
                },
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
                    Name = "AdminUpdate",
                    Label = "Admin update contents"
                }
            };

            var activityOperations = (await _activityStore.FindAllAsync(a =>
                (a.Key.Contains("approve") || a.Key.Contains("upload") || a.Key.Contains("ingest")
                || a.Key.Contains("export")
                || a.Key.Contains("user_task"))
                && !a.Disabled
            )).Select(a => new OperationViewModel
            {
                Name = a.Key.ToLower(),
                Label = a.Name,
                Description = a.Description
            });

            var approves = activityOperations.Where(a => a.Name.Contains("approve"));
            var activties = activityOperations.Where(a => !a.Name.Contains("approve"))
                .OrderBy(o => o.Name.Contains("upload")? 0
                : o.Name.Contains("ingest") ? 1 : 2);

            var extendedOperations = await OperationFactory.GetOperationsAsync<Programme, Users>();
            return operations.Concat(approves).Concat(new OperationViewModel[]
            {
                new OperationViewModel
                {
                    Name = "Download",
                    Label = "Download"
                }
            }).Concat(activties).Concat(extendedOperations);
        }

        public Task<IEnumerable<ResourceClaimViewModel>> GetResourcesAsync(Groups target, OperationAuthorizationRequirement operation = null)
        {
            throw new NotImplementedException();
        }

        public async Task<ResourceClaimsResult> GetResourcesAsync(Groups target, ResourceClaimsRequest request)
        {
            var operation = request.Operation ?? PermissionRequirement.Allow;
            var currentAssigneds = await GetCurrentAssignedValuesAsync(_currentUserAccessor.ClaimsPrincipal, PermissionRequirement.Assignment);
            var currentAssignedIds = currentAssigneds.GetGuidValues();

            var targetAssigneds = await GetAssignedValuesAsync(target, operation);
            var targetAssingedIds = targetAssigneds.GetGuidValues();

            var query = _programmeStore.Query().Where(p => !p.Disabled);

            var isGod = _currentUserAccessor.ClaimsPrincipal.IsInRole("god") || _currentUserAccessor.ClaimsPrincipal.IsInRole("administrators");
            if (!isGod)
            {
                query = query.Where(u => currentAssignedIds.Contains(u.Id) || u.CreatedUser== _currentUserAccessor.ClaimsPrincipal.GetName());
            }

            if (!string.IsNullOrWhiteSpace(request.FilterText))
            {
                var filterText = request.FilterText;
                query = query.Where(u => u.Code.Contains(filterText)
                || u.Name.Contains(filterText) || u.Description.Contains(filterText));
            }
            if (request.FilterAllowed)
            {
                query = query.Where(g => targetAssingedIds.Contains(g.Id));
            }

            if (request.FilterNotAllowed)
            {
                query = query.Where(g => !targetAssingedIds.Contains(g.Id));
            }

            var total = query.Count();
            var programmes = query
                .OrderBy(p => p.Code).ThenBy(p => p.Name).ThenBy(p => p.Description)
                .Skip((request.Page > 0 ? request.Page - 1 : 0) * request.PageSize).Take(request.PageSize).ToList();

            var data = new ResourceClaimViewModel()
            {
                Label = "/",
                Expanded = true
            };

            var programIds = programmes.Select(p => p.Id).ToList();

            var programChannelsQuery = _programChannelStore.Query().Where(p => programIds.Contains(p.ProgrammeId) && !p.Channel.Disabled)
                .Select(p => new { p.ProgrammeId, ChannelName = p.Channel.Name });
            var programChannels = await _programChannelStore.GetResultAsync(programChannelsQuery);

            var grouppedChannels = programChannels.DistinctBy(p => p.ProgrammeId)
                .GroupBy(p => p.ChannelName);

            if (grouppedChannels.Count() > 1)
            {
                data.Childs = grouppedChannels.Select(g => new ResourceClaimViewModel
                {
                    Label = g.Key,
                    Description = g.Key,
                    Expanded = false,
                    Childs = programmes.Where(p => g.Any(pc => pc.ProgrammeId == p.Id)).Select(p =>
                    {
                        return new ResourceClaimViewModel
                        {
                            Label = p.Name,
                            Value = p.Id.ToString(),
                            Description = (p.Description ?? p.Name) + " - " + p.Code,
                            Allowed = targetAssingedIds.Contains(p.Id)
                        };
                    })
                });
            }
            else
            {
                data.Label = grouppedChannels.FirstOrDefault()?.Key ?? "/";
                data.Childs = programmes.Select(p => new ResourceClaimViewModel
                {
                    Label = p.Name,
                    Value = p.Id.ToString(),
                    Description = (p.Description ?? p.Name) + " - " + p.Code,
                    Allowed = targetAssingedIds.Contains(p.Id)
                });
            }

            return new ResourceClaimsResult
            {
                Total = total,
                Data = new List<ResourceClaimViewModel>() { data },
                Request = request
            };
        }

        async Task<IEnumerable<Claim>> GetCurrentAssignedValuesAsync(ClaimsPrincipal user, OperationAuthorizationRequirement operation = null)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }
            operation = operation ?? PermissionRequirement.Assignment;

            var claimType = operation.IsEquals(PermissionRequirement.Allow) ? ProgrammeAuthorizationOptions.ProgrammeClaimPrefix : operation.GetClaimType(ProgrammeAuthorizationOptions.ProgrammeClaimPrefix);

            var userClaims =
                    user.FindAll(c => c.Type == claimType);

            return userClaims;
        }

        async Task<IEnumerable<Claim>> GetAssignedValuesAsync(Groups group, OperationAuthorizationRequirement operation = null)
        {
            if (group == null)
            {
                throw new ArgumentNullException(nameof(group));
            }

            operation = operation ?? PermissionRequirement.Allow;
            var claimType = operation.IsEquals(PermissionRequirement.Allow) ? ProgrammeAuthorizationOptions.ProgrammeClaimPrefix :
                operation.GetClaimType(ProgrammeAuthorizationOptions.ProgrammeClaimPrefix);
            return await _groupStore.GetClaimsAsync(group, claimType);
        }

        public async Task<IEnumerable<Groups>> GetTargetsByClaimAsync(Claim claim, Groups type)
        {
            var (state, groups) = await _groupStore.GetGroupsHaveClaimAsync(claim);
            if (state.Succeeded)
            {
                return groups;
            }
            return null;
        }

        public async Task<OperationResult> SetResourcesAsync(Groups target, OperationAuthorizationRequirement operation, params ResourceClaimViewModel[] resources)
        {
            operation = operation ?? PermissionRequirement.Allow;

            IEnumerable<ResourceClaimViewModel> manageds;
            var isGod = _currentUserAccessor.ClaimsPrincipal.IsInRole("god") || _currentUserAccessor.ClaimsPrincipal.IsInRole("administrators");
            if (isGod)
            {
                manageds = resources;
            }
            else
            {
                var currentAssigneds = await GetCurrentAssignedValuesAsync(_currentUserAccessor.ClaimsPrincipal, PermissionRequirement.Assignment);
                var currentAssignedIds = currentAssigneds.Select(c => c.Value.ToLower());
                manageds = resources.Where(r => currentAssignedIds.Contains(r.Value.ToLower()));
            }

            var claimType = operation.IsEquals(PermissionRequirement.Allow) ? ProgrammeAuthorizationOptions.ProgrammeClaimPrefix :
               operation.GetClaimType(ProgrammeAuthorizationOptions.ProgrammeClaimPrefix);

            var allowValues = manageds.Where(r => r.Allowed && r.Value != null && r.Value != "")
                .Select(r => r.Value.ToLower());
            var notAllowValues = manageds.Where(r => !r.Allowed && r.Value != null && r.Value != "")
                .Select(r => r.Value.ToLower());

            var result = await _groupStore.ReplaceClaimValuesAsync(target, claimType, notAllowValues.ToArray(), allowValues.ToArray());
            if (result.Succeeded)
            {
                return new OperationResult().OperationSucceeded("Programme has been changed.");
            }
            return result;
        }

        #endregion
    }
}
