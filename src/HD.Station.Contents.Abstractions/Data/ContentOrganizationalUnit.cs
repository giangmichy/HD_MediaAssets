using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using HD.Station.HumanResource;
using Newtonsoft.Json;

namespace HD.Station.Contents.Data
{
    public class ContentOrganizationalUnit
    {
        public Guid Id { get; set; }
        public Guid ContentId { get; set; }
        public Guid OrganizationalUnitId { get; set; }
        public bool Disabled { get; set; }

        [ForeignKey(nameof(ContentId))]
        [JsonIgnore]
        public virtual Content Content { get; set; }
        [ForeignKey(nameof(OrganizationalUnitId))]
        public virtual Groups OrganizationalUnit { get; set; }
    }
}
