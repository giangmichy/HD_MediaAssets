using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HD.TVAD.Entities.Entities.Security
{
    [Table("PermissionTypes", Schema = "Security")]
    public class PermissionType
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [StringLength(256)]
        public string Name { get; set; }

        [Required]
        public string DisplayName { get; set; }

        public string SelectCommand { get; set; }

        public int DisplayOrder { get; set; }

        public bool NeedTranslate { get; set; }

        [ForeignKey(nameof(PermissionTypeValue.TypeId))]
        public ICollection<PermissionTypeValue> Values = new HashSet<PermissionTypeValue>();
    }
}
