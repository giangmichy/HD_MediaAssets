using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Data
{
    public class AccountInfo
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string? Password { get; set; }

        public string? Email { get; set; }
        public string? AccessKey { get; set; }
        public Guid ChannelId { get; set; }

        public virtual Channel? Channel { get; set; }
    }
}
