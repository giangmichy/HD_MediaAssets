using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.TVAD.Web.Features.Tools.PermissionType.Models
{
    public class PermissionTypeModel
    {
        [Display(Name = "Id")]
        public  Guid id { get; set; }

        [Required]
        [StringLength(256)]
        [Display(Name = "Name")]
        public string name { get; set; }

        [Required]
        [Display(Name = "Display name")]
        public string displayName { get; set; }

        [Display(Name = "Select command")]
        public string selectCommand { get; set; }

        [Display(Name = "Display order")]
        public int displayOrder { get; set; }

        [Display(Name = "Need translate")]
        public bool needTranslate { get; set; }
    }
}
