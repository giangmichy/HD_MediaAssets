using System;
using System.Collections.Generic;

namespace HD.Station.Content.Data
{
    public partial class AccessZone
    {
        public AccessZone()
        {
            StorageLocationAccessZone = new HashSet<StorageLocationAccessZone>();
        }

        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public virtual ICollection<StorageLocationAccessZone> StorageLocationAccessZone { get; set; }
    }
}
