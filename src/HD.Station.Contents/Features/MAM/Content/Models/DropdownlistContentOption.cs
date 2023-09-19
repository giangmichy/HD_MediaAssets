using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Features.MAM.Contents.Models
{
    public class DropdownlistContentOption
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Group { get; set; }
        public Guid? GroupId { get; set; }
    }
}
