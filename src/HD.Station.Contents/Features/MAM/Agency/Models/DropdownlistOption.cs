using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Models
{
    public class DropdownlistOption
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string? Group { get; set; }
        public Guid? GroupId { get; set; }
        public string? Icon { get; set; }
        public string? Url { get; set; }
    }
}
