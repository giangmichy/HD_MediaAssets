using HD.MediaAssets.Entities.Context;
using HD.MediaAssets.Entities.Entities.Security;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.StartData
{
    public enum UserPermissions
    {
        [Display(Name = "Manager")]
        Manager,
        [Display(Name = "Manager user group")]
        Manager_UserGroup,
        [Display(Name = "Edit user group")]
        Manager_UserGroup_Edit,
        [Display(Name = "Set permission for user group")]
        Manager_UserGroup_Permission,
        [Display(Name = "Manager user")]
        Manager_User,
        [Display(Name = "Edit user")]
        Manager_User_Edit,
        [Display(Name = "Set group for user")]
        Manager_User_UserGroup,
        [Display(Name = "Set permission for user")]
        Manager_User_Permission
    }

    public static class UserPermissionExtensions
    {
        public static void RegisterAll(TVAdContext context)
        {
            Dictionary<string, string> permissions = new Dictionary<string, string>();
            foreach (UserPermissions permission in Enum.GetValues(typeof(UserPermissions)))
            {
                permissions.Add(permission.ToString(), permission.GetDisplayName());
            }

            // Get all permission in db
            var pType = PermissionTypeEnum.UserPermission.ToString();
            var dbPermissions = context.Security_Permissions.Where(p => p.Type == pType).ToList();
            context.Security_Permissions.RemoveRange(dbPermissions.Where(p => !permissions.ContainsKey(p.Value)));
            context.SaveChanges();

            // Add or update permission
            Dictionary<string, int> indexs = new Dictionary<string, int>();
            foreach (var permission in permissions)
            {
                var parentName = "";
                var lastIndex = permission.Key.LastIndexOf('_');
                if (lastIndex >= 0)
                    parentName = permission.Key.Substring(0, lastIndex);

                var permissionOld = context.Security_Permissions
                    .Where(p => p.Type == pType && p.Value == permission.Key)
                    .Include(p => p.Parent)
                    .FirstOrDefault();

                var index = 0;
                if (indexs.ContainsKey(parentName))
                    index = indexs[parentName] + 1;
                if (indexs.ContainsKey(parentName))
                    indexs.Remove(parentName);
                indexs.Add(parentName, index);
                if (permissionOld == null)
                {
                    context.Security_Permissions.Add(new Entities.Entities.Security.Permission()
                    {
                        Type = PermissionTypeEnum.UserPermission.ToString(),
                        Value = permission.Key,
                        DisplayName = permission.Value,
                        Parent = parentName == "" ? null : context.Security_Permissions.Local.FirstOrDefault(p => p.Type == pType && p.Value == parentName),
                        Index = index
                    });
                }
                else if (permissionOld.DisplayName != permission.Value
                    || (parentName == "" && permissionOld.Parent != null)
                    || (parentName != "" && (permissionOld.Parent == null || permissionOld.Parent.Value != parentName))
                    || permissionOld.Index != index)
                {
                    permissionOld.DisplayName = permission.Value;
                    permissionOld.Parent = parentName == "" ? null : context.Security_Permissions.Local.FirstOrDefault(g => g.Type == PermissionTypeEnum.UserPermission.ToString() && g.Value == parentName);
                    permissionOld.Index = index;
                }
            }
            context.SaveChanges();

            #region Set full quyền cho root
            var rootGroup = context.Security_Groups.Where(g => g.ParentId == null).Include(g => g.Group_Permissions).First();

            var pids = rootGroup.Group_Permissions.Select(p => p.PermissionId).ToList();
            var permissionMiss = context.Security_Permissions
                .Where(p => p.Type == pType)
                .Where(p => !pids.Contains(p.Id))
                .ToList();
            if (permissionMiss.Count > 0)
            {
                foreach (var permission in permissionMiss)
                    rootGroup.Group_Permissions.Add(new Group_Permission()
                    {
                        Group = rootGroup,
                        Permission = permission
                    });
                context.SaveChanges();
            }
            #endregion
        }
    }
}
