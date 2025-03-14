using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents.Data;

namespace HD.Station.Contents.Models
{
    public class AccountInfoIndexViewModel
    {
        public string? Filter { get; set; }
        public bool IncludeDisabled { get; set; }
        public Guid? ChannelId { get; set; }
        public Channel? Channel { get; set; }
    }
}
