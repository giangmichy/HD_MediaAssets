using System;
using System.Collections.Generic;

namespace HD.MediaAssets.ApplicationCore.Entities
{
    public partial class Register
    {
        public Register()
        {
            Assets = new HashSet<Asset>();
        }

        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public virtual ICollection<Asset> Assets { get; set; }
    }
}
