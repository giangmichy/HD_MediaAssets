using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HD.TVAD.Entities.Entities.Security
{
    [Table("PermissionTypeValues", Schema = "Security")]
    public class PermissionTypeValue
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid TypeId { get; set; }

        [ForeignKey(nameof(TypeId))]
        public PermissionType Type { get; set; }

        public Guid? ParentId { get; set; }

        [ForeignKey(nameof(ParentId))]
        public PermissionTypeValue Parent { get; set; }

        [ForeignKey(nameof(ParentId))]
        public ICollection<PermissionTypeValue> Childrens { get; } = new HashSet<PermissionTypeValue>();

        [Required]
        [StringLength(256)]
        public string Name { get; set; }

        [Required]
        public string DisplayName { get; set; }

        public int Index { get; set; }
    }
}
