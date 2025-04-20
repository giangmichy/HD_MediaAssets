using HD.Station.HumanResource;
using HD.Station.Security.Data;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HD.Station.Security
{
    public class GroupProgrammeAssignment : GroupResourceAssignment<Users, Roles, Groups>
    {
        public GroupProgrammeAssignment(IServiceProvider serviceProvider)
        {
            ClaimsStore = serviceProvider.GetService<ProgrammeClaimsManager>();
        }
        public override bool _IsUserSupported => true;

        public override bool _IsRoleSupported => false;

        public override bool _IsGroupSupported => true;

        public override string Name => "Programme";
        public override object ViewOptions => new {
            checkboxes = new { checkChildren = true },
            filterAllowed = true,
            filterAllowedText = "Assigned",
            filterNotAllowed = true,
            filterNotAllowedText = "Not assigned",
        };
        public override string Description => "Programme";
        public override string PartialView => "_PagableResourcesAssignmentPartial";

        public override ResourceClaimsRequest DefaultResourceClaimsRequest => new ResourceClaimsRequest
        {
            Operation = PermissionRequirement.Allow,
            Page = 1,
            PageSize = 1000
        };
    }
}
