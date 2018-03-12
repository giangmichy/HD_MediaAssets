
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.TVAD.Web.Features.Tools.PermissionType.Models
{
    public class PermissionTypeValueModel
    {
        [Display(Name = "Id")]
        public Guid id { get; set; }

        [Display(Name = "Parent")]
        public Guid? parentId { get; set; }

        [Display(Name = "Type")]
        public Guid typeId { get; set; }

        [Display(Name = "Name")]
        [Required]
        [StringLength(256)]
        public string name { get; set; }

        [Display(Name = "Display name")]
        [Required]
        public string displayName { get; set; }

        [Display(Name = "Index")]
        public int index { get; set; }
    }
}
