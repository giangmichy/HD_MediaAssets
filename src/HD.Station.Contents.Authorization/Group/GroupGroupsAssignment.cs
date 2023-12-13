using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.Station.HumanResource;
using HD.Station.Security;
using HD.Station.Security.Data;
using Microsoft.Extensions.DependencyInjection;

namespace HD.Station.Contents.Authorization
{
    public class GroupGroupsAssignment: GroupResourceAssignment<Users, Roles, Groups> {
        public override IResourceClaimsManager ClaimsStore { get; set; }
        public GroupGroupsAssignment(IServiceProvider serviceProvider) {
            ClaimsStore = serviceProvider.GetService<GroupClaimsManager>();
        }

        public override bool _IsUserSupported => false;
        public override bool _IsRoleSupported => false;
        public override bool _IsGroupSupported => true;

        public override string Name => "Groups";

        public override string Description => "Specify the groups of group";
        public override string PartialView => "_ResourcesAssignmentPartialV2";
        public override object ViewOptions => new
        {
            filterAllowed = true,
            filterAllowedText = "Assigned",
            //filterNotAllowed = true,
            //filterNotAllowedText = "Not assigned",
        };
    }
}
